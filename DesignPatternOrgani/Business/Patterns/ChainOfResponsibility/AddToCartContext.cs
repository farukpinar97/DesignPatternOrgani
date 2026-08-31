using DesignPatternOrgani.Entities.Concrete;

namespace DesignPatternOrgani.Business.Patterns.ChainOfResponsibility;

public class AddToCartContext
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }

    public int? AppUserId { get; init; }
    public Guid? AnonymousId { get; init; }

    public Product? Product { get; set; }
    public Cart? Cart { get; set; }
    public CartItem? ExistingItem { get; set; }
    public int ExistingQuantity => ExistingItem?.Quantity ?? 0;

    public List<string> Errors { get; } = new();
    public bool IsValid => Errors.Count == 0;

    public void Fail(string message) => Errors.Add(message);
}
