using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DesignPatternOrgani.Business.Patterns.Observer;
using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Entities.Enums;
using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly ICartService _cart;
    private readonly IOrderPublisher _publisher;
    private readonly IHttpContextAccessor _http;

    public OrderService(IUnitOfWork uow, ICartService cart,
                        IOrderPublisher publisher, IHttpContextAccessor http)
    {
        _uow = uow;
        _cart = cart;
        _publisher = publisher;
        _http = http;
    }

    public async Task<OrderResultVm> CreateOrderAsync(CheckoutViewModel model)
    {
        var user = _http.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
            return Fail("Sipariş vermek için giriş yapmalısınız.");

        var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var userName = user.Identity.Name ?? "bilinmiyor";

        var cart = await _cart.GetCartAsync();

        if (cart.IsEmpty)
            return Fail("Sepetiniz boş.");

        await _uow.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                AppUserId = userId,
                SubTotal = cart.SubTotal,
                DiscountAmount = cart.DiscountAmount,
                ShippingCost = cart.ShippingCost,
                GrandTotal = cart.GrandTotal,
                CouponCode = cart.CouponCode,
                Status = OrderStatus.Pending,
                ShippingAddress = model.ShippingAddress,
                PhoneNumber = model.PhoneNumber
            };

            foreach (var line in cart.Lines)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = line.ProductId,
                    ProductName = line.ProductName,
                    UnitPrice = line.UnitPrice,
                    Quantity = line.Quantity
                });
            }

            await _uow.Orders.AddAsync(order);
            await _uow.SaveChangesAsync();   

            await _publisher.NotifyAsync(new OrderCreatedEvent
            {
                Order = order,
                UserName = userName
            });

            await _cart.ClearAsync();

            await _uow.CommitAsync();

            AppLogger.Instance.Info($"Sipariş tamamlandı: {order.OrderNumber}", nameof(OrderService));

            return new OrderResultVm
            {
                Success = true,
                Message = "Siparişiniz alındı.",
                OrderId = order.Id,
                OrderNumber = order.OrderNumber
            };
        }
        catch (Exception ex)
        {
            await _uow.RollbackAsync();
            AppLogger.Instance.Error($"Sipariş oluşturulamadı: {ex.Message}", nameof(OrderService));

            return Fail($"Sipariş oluşturulamadı: {ex.Message}");
        }
    }

    private static string GenerateOrderNumber()
        => $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    private static OrderResultVm Fail(string message)
        => new() { Success = false, Message = message };
}
