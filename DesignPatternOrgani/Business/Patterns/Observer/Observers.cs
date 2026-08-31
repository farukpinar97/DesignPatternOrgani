using DesignPatternOrgani.Business.Patterns.Singleton;
using DesignPatternOrgani.DataAccess.UnitOfWork;
using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Business.Patterns.Observer;

public class StockReducerObserver : IOrderObserver, ICriticalObserver
{
    private readonly IUnitOfWork _uow;

    public StockReducerObserver(IUnitOfWork uow) => _uow = uow;

    public string Name => "Stok Düşme";

    public async Task OnOrderCreatedAsync(OrderCreatedEvent e)
    {
        foreach (var item in e.Items)
        {
            var product = await _uow.Products.GetByIdAsync(item.ProductId);
            if (product is null)
                throw new InvalidOperationException($"Ürün bulunamadı: {item.ProductId}");

            if (product.Stock < item.Quantity)
                throw new InvalidOperationException(
                    $"{product.Name} için yetersiz stok. Kalan: {product.Stock}, istenen: {item.Quantity}");

            product.Stock -= item.Quantity;
            _uow.Products.Update(product);

            if (product.Stock == 0)
                AppLogger.Instance.Warning($"{product.Name} stoğu tükendi.", nameof(StockReducerObserver));
        }
    }
}

public class DatabaseLogObserver : IOrderObserver
{
    private readonly IUnitOfWork _uow;

    public DatabaseLogObserver(IUnitOfWork uow) => _uow = uow;

    public string Name => "Veritabanı Log";

    public async Task OnOrderCreatedAsync(OrderCreatedEvent e)
    {
        await _uow.Logs.AddAsync(new LogRecord
        {
            Level = AppLogLevel.Info,
            Source = nameof(DatabaseLogObserver),
            UserName = e.UserName,
            Message = $"Sipariş oluşturuldu. No: {e.Order.OrderNumber}, " +
                      $"Tutar: {e.Order.GrandTotal:N2} ₺, Kalem: {e.Items.Count}"
        });
    }
}

public class FileLogObserver : IOrderObserver
{
    public string Name => "Dosya Log";

    public Task OnOrderCreatedAsync(OrderCreatedEvent e)
    {
        AppLogger.Instance.Info(
            $"Sipariş {e.Order.OrderNumber} | Kullanıcı: {e.UserName} | " +
            $"Ara toplam: {e.Order.SubTotal:N2} ₺ | İndirim: {e.Order.DiscountAmount:N2} ₺ | " +
            $"Kargo: {e.Order.ShippingCost:N2} ₺ | Genel toplam: {e.Order.GrandTotal:N2} ₺",
            nameof(FileLogObserver));

        return Task.CompletedTask;
    }
}

public class EmailNotificationObserver : IOrderObserver
{
    public string Name => "E-posta Bildirimi";

    public Task OnOrderCreatedAsync(OrderCreatedEvent e)
    {
        AppLogger.Instance.Info(
            $"[E-POSTA] Alıcı: {e.UserName} — Siparişiniz alındı. Sipariş no: {e.Order.OrderNumber}",
            nameof(EmailNotificationObserver));

        return Task.CompletedTask;
    }
}
