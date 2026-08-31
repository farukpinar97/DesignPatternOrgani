using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Business.Patterns.ChainOfResponsibility;

public class ProductExistsHandler : AddToCartHandlerBase
{
    private readonly IUnitOfWork _uow;
    public ProductExistsHandler(IUnitOfWork uow) => _uow = uow;

    protected override async Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        var product = await _uow.Products.Query(tracking: true)
            .FirstOrDefaultAsync(p => p.Id == ctx.ProductId);

        if (product is null)
        {
            ctx.Fail("Ürün bulunamadı.");
            return false;
        }

        if (!product.IsActive)
        {
            ctx.Fail($"{product.Name} şu anda satışta değil.");
            return false;
        }

        ctx.Product = product;
        return true;
    }
}

public class QuantityValidationHandler : AddToCartHandlerBase
{
    protected override Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        if (ctx.Quantity < 1)
        {
            ctx.Fail("Adet en az 1 olmalıdır.");
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}

public class CartResolveHandler : AddToCartHandlerBase
{
    private readonly IUnitOfWork _uow;
    public CartResolveHandler(IUnitOfWork uow) => _uow = uow;

    protected override async Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        if (ctx.AppUserId is null && ctx.AnonymousId is null)
        {
            ctx.Fail("Sepet kimliği çözümlenemedi.");
            return false;
        }

        var cart = await _uow.Carts.Query(tracking: true)
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => ctx.AppUserId != null
                ? c.AppUserId == ctx.AppUserId
                : c.AnonymousId == ctx.AnonymousId);

        if (cart is null)
        {
            cart = new Cart { AppUserId = ctx.AppUserId, AnonymousId = ctx.AnonymousId };
            await _uow.Carts.AddAsync(cart);
        }

        ctx.Cart = cart;
        ctx.ExistingItem = cart.Items.FirstOrDefault(i => i.ProductId == ctx.ProductId);
        return true;
    }
}

public class MaxOrderQuantityHandler : AddToCartHandlerBase
{
    protected override Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        var product = ctx.Product!;
        var requested = ctx.ExistingQuantity + ctx.Quantity;

        if (requested > product.MaxOrderQuantity)
        {
            ctx.Fail($"Bu üründen en fazla {product.MaxOrderQuantity} adet alabilirsiniz. " +
                     $"Sepetinizde zaten {ctx.ExistingQuantity} adet var.");
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}

public class StockAvailabilityHandler : AddToCartHandlerBase
{
    protected override Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        var product = ctx.Product!;
        var requested = ctx.ExistingQuantity + ctx.Quantity;

        if (product.Stock <= 0)
        {
            ctx.Fail($"{product.Name} stokta kalmadı.");
            return Task.FromResult(false);
        }

        if (requested > product.Stock)
        {
            ctx.Fail($"Yetersiz stok. {product.Name} için kalan adet: {product.Stock}.");
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}

public class CartCapacityHandler : AddToCartHandlerBase
{
    private const int MaxDistinctItems = 20;

    protected override Task<bool> ProcessAsync(AddToCartContext ctx)
    {
        var isNewItem = ctx.ExistingItem is null;

        if (isNewItem && ctx.Cart!.Items.Count >= MaxDistinctItems)
        {
            ctx.Fail($"Sepetinizde en fazla {MaxDistinctItems} farklı ürün bulunabilir.");
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}
