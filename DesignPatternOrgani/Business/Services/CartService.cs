using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DesignPatternOrgani.Business.Patterns.ChainOfResponsibility;
using DesignPatternOrgani.Business.Patterns.Strategy;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public class CartService : ICartService
{
    private const string GuestCookieName = "OrganicShop.CartId";

    private readonly IUnitOfWork _uow;
    private readonly IAddToCartChain _chain;
    private readonly IHttpContextAccessor _http;

    public CartService(IUnitOfWork uow, IAddToCartChain chain, IHttpContextAccessor http)
    {
        _uow = uow;
        _chain = chain;
        _http = http;
    }

    private int? CurrentUserId
    {
        get
        {
            var user = _http.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true) return null;

            var raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    private Guid? GetOrCreateAnonymousId()
    {
        if (CurrentUserId is not null) return null;

        var ctx = _http.HttpContext;
        if (ctx is null) return null;

        if (ctx.Request.Cookies.TryGetValue(GuestCookieName, out var raw) && Guid.TryParse(raw, out var existing))
            return existing;

        var created = Guid.NewGuid();
        ctx.Response.Cookies.Append(GuestCookieName, created.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });

        return created;
    }

    private async Task<Cart?> LoadCartAsync(bool tracking = false)
    {
        var userId = CurrentUserId;
        var anonId = userId is null ? GetOrCreateAnonymousId() : null;

        if (userId is null && anonId is null) return null;

        return await _uow.Carts.Query(tracking)
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(c => userId != null
                ? c.AppUserId == userId
                : c.AnonymousId == anonId);
    }

    public async Task<CartViewModel> GetCartAsync()
    {
        var cart = await LoadCartAsync();
        var model = new CartViewModel();

        if (cart is null) return model;

        model.Lines = cart.Items
            .OrderBy(i => i.CreatedDate)
            .Select(i => new CartLineVm
            {
                CartItemId = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                CategoryName = i.Product.Category?.Name ?? string.Empty,
                ImageUrl = i.Product.ImageUrl,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                MaxOrderQuantity = i.Product.MaxOrderQuantity,
                Stock = i.Product.Stock
            })
            .ToList();

        await ApplyPricingStrategiesAsync(model, cart.CouponCode);
        return model;
    }

    private async Task ApplyPricingStrategiesAsync(CartViewModel model, string? couponCode)
    {
        var coupon = string.IsNullOrWhiteSpace(couponCode)
            ? null
            : await _uow.Coupons.Query().FirstOrDefaultAsync(c => c.Code == couponCode);

        var discountStrategy = DiscountStrategyFactory.Create(coupon, model.SubTotal);
        var shippingStrategy = ShippingStrategyFactory.Create(model.SubTotal, model.TotalQuantity);

        model.CouponCode = coupon?.Code;
        model.DiscountAmount = discountStrategy.Calculate(model.SubTotal);
        model.DiscountStrategyName = discountStrategy.Name;
        model.ShippingCost = shippingStrategy.Calculate(model.SubTotal);
        model.ShippingStrategyName = shippingStrategy.Name;
        model.FreeShippingThreshold = ShippingStrategyFactory.FreeShippingThreshold;
    }

    public async Task<CartOperationResult> ApplyCouponAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return await FailAsync("Kupon kodu giriniz.");

        code = code.Trim().ToUpperInvariant();

        var cart = await LoadCartAsync(tracking: true);
        if (cart is null || cart.Items.Count == 0)
            return await FailAsync("Sepetiniz boş.");

        var coupon = await _uow.Coupons.Query().FirstOrDefaultAsync(c => c.Code == code);

        if (coupon is null || !coupon.IsActive)
            return await FailAsync("Geçersiz kupon kodu.");

        if (coupon.ExpiryDate < DateTime.Now)
            return await FailAsync("Bu kuponun süresi dolmuş.");

        var subTotal = cart.Items.Sum(i => i.UnitPrice * i.Quantity);
        if (subTotal < coupon.MinimumCartAmount)
            return await FailAsync($"Bu kupon en az {coupon.MinimumCartAmount:N2} ₺ tutarındaki sepetlerde geçerli.");

        cart.CouponCode = coupon.Code;
        await _uow.SaveChangesAsync();

        return await SuccessAsync($"{coupon.Code} kuponu uygulandı.");
    }

    public async Task<CartOperationResult> RemoveCouponAsync()
    {
        var cart = await LoadCartAsync(tracking: true);
        if (cart is null) return await FailAsync("Sepet bulunamadı.");

        cart.CouponCode = null;
        await _uow.SaveChangesAsync();

        return await SuccessAsync("Kupon kaldırıldı.");
    }


    public async Task<CartOperationResult> AddToCartAsync(int productId, int quantity)
    {
        var context = new AddToCartContext
        {
            ProductId = productId,
            Quantity = quantity,
            AppUserId = CurrentUserId,
            AnonymousId = GetOrCreateAnonymousId()
        };

        await _chain.ExecuteAsync(context);

        if (!context.IsValid)
            return await FailAsync(string.Join(" ", context.Errors));

        if (context.ExistingItem is not null)
        {
            context.ExistingItem.Quantity += quantity;
        }
        else
        {
            context.Cart!.Items.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = context.Product!.CurrentPrice
            });
        }

        await _uow.SaveChangesAsync();

        return await SuccessAsync($"{context.Product!.Name} sepete eklendi.");
    }

    public async Task<CartOperationResult> UpdateQuantityAsync(int cartItemId, int quantity)
    {
        var cart = await LoadCartAsync(tracking: true);
        var item = cart?.Items.FirstOrDefault(i => i.Id == cartItemId);

        if (item is null)
            return await FailAsync("Sepet satırı bulunamadı.");

        if (quantity < 1)
            return await FailAsync("Adet en az 1 olmalıdır.");

        if (quantity > item.Product.Stock)
            return await FailAsync($"Yetersiz stok. Kalan adet: {item.Product.Stock}.");

        if (quantity > item.Product.MaxOrderQuantity)
            return await FailAsync($"Bu üründen en fazla {item.Product.MaxOrderQuantity} adet alabilirsiniz.");

        item.Quantity = quantity;
        await _uow.SaveChangesAsync();

        return await SuccessAsync("Sepet güncellendi.");
    }

    public async Task<CartOperationResult> RemoveAsync(int cartItemId)
    {
        var cart = await LoadCartAsync(tracking: true);
        var item = cart?.Items.FirstOrDefault(i => i.Id == cartItemId);

        if (item is null)
            return await FailAsync("Sepet satırı bulunamadı.");

        _uow.CartItems.Remove(item);
        await _uow.SaveChangesAsync();

        return await SuccessAsync("Ürün sepetten çıkarıldı.");
    }

    public async Task<CartOperationResult> ClearCartAsync()
    {
        var cart = await LoadCartAsync(tracking: true);

        if (cart is null || cart.Items.Count == 0)
            return await FailAsync("Sepetiniz zaten boş.");

        var count = cart.Items.Count;

        _uow.CartItems.RemoveRange(cart.Items);
        cart.CouponCode = null;
        await _uow.SaveChangesAsync();

        return await SuccessAsync($"{count} ürün sepetten çıkarıldı.");
    }

    public async Task ClearAsync()
    {
        var cart = await LoadCartAsync(tracking: true);
        if (cart is null || cart.Items.Count == 0) return;

        _uow.CartItems.RemoveRange(cart.Items);
        await _uow.SaveChangesAsync();
    }


    private async Task<CartOperationResult> SuccessAsync(string message)
    {
        var cart = await GetCartAsync();
        return new CartOperationResult
        {
            Success = true,
            Message = message,
            TotalQuantity = cart.TotalQuantity,
            SubTotal = cart.SubTotal
        };
    }

    private async Task<CartOperationResult> FailAsync(string message)
    {
        var cart = await GetCartAsync();
        return new CartOperationResult
        {
            Success = false,
            Message = message,
            TotalQuantity = cart.TotalQuantity,
            SubTotal = cart.SubTotal
        };
    }
}
