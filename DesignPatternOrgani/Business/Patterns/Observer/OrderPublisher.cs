using DesignPatternOrgani.Business.Patterns.Singleton;

namespace DesignPatternOrgani.Business.Patterns.Observer;

public class OrderPublisher : IOrderPublisher
{
    private readonly List<IOrderObserver> _observers = new();

    public OrderPublisher(IEnumerable<IOrderObserver> observers)
    {
        foreach (var observer in observers)
            Attach(observer);
    }

    public void Attach(IOrderObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Detach(IOrderObserver observer) => _observers.Remove(observer);

    public async Task NotifyAsync(OrderCreatedEvent e)
    {
        foreach (var observer in _observers)
        {
            try
            {
                await observer.OnOrderCreatedAsync(e);
            }
            catch (Exception ex)
            {

                AppLogger.Instance.Error(
                    $"{observer.Name} gözlemcisi hata verdi: {ex.Message}", nameof(OrderPublisher));

                if (observer is ICriticalObserver)
                    throw;
            }
        }
    }
}

/// <summary>Hatası siparişi iptal ettirmesi gereken gözlemciler bu arayüzü uygular.</summary>
public interface ICriticalObserver { }
