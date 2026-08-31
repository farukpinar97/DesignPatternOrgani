namespace DesignPatternOrgani.Business.Patterns.Observer;

public interface IOrderObserver
{
    string Name { get; }
    Task OnOrderCreatedAsync(OrderCreatedEvent e);
}

public interface IOrderPublisher
{
    void Attach(IOrderObserver observer);
    void Detach(IOrderObserver observer);
    Task NotifyAsync(OrderCreatedEvent e);
}
