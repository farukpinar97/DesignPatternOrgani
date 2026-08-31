using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Business.Patterns.Observer;

public class OrderCreatedEvent
{
    public Order Order { get; init; } = null!;
    public string UserName { get; init; } = string.Empty;
    public DateTime OccurredAt { get; init; } = DateTime.Now;

    public IReadOnlyList<OrderItem> Items => Order.Items.ToList();
}
