namespace DesignPatternOrgani.Business.Patterns.Strategy;

public interface IShippingStrategy
{
    string Name { get; }
    decimal Calculate(decimal subTotal);
}

public class FreeShippingStrategy : IShippingStrategy
{
    public string Name => "Ücretsiz kargo";
    public decimal Calculate(decimal subTotal) => 0m;
}

public class StandardShippingStrategy : IShippingStrategy
{
    public const decimal Fee = 49.90m;

    public string Name => "Standart kargo";
    public decimal Calculate(decimal subTotal) => Fee;
}

public class HeavyCartShippingStrategy : IShippingStrategy
{
    public string Name => "Ağır sepet kargosu";
    public decimal Calculate(decimal subTotal) => 79.90m;
}

public static class ShippingStrategyFactory
{
    public const decimal FreeShippingThreshold = 500m;
    private const int HeavyCartItemCount = 15;

    public static IShippingStrategy Create(decimal subTotal, int totalQuantity)
    {
        if (subTotal <= 0) return new FreeShippingStrategy();
        if (subTotal >= FreeShippingThreshold) return new FreeShippingStrategy();
        if (totalQuantity >= HeavyCartItemCount) return new HeavyCartShippingStrategy();

        return new StandardShippingStrategy();
    }
}
