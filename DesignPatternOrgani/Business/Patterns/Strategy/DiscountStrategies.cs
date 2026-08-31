using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Business.Patterns.Strategy;

public interface IDiscountStrategy
{
    string Name { get; }
    decimal Calculate(decimal subTotal);
}

public class NoDiscountStrategy : IDiscountStrategy
{
    public string Name => "İndirim yok";
    public decimal Calculate(decimal subTotal) => 0m;
}

public class PercentageDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _percent;
    private readonly string _code;

    public PercentageDiscountStrategy(string code, decimal percent)
    {
        _code = code;
        _percent = percent;
    }

    public string Name => $"{_code} (%{_percent:0.##} indirim)";

    public decimal Calculate(decimal subTotal)
        => Math.Round(subTotal * _percent / 100m, 2);
}

public class FixedAmountDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _amount;
    private readonly string _code;

    public FixedAmountDiscountStrategy(string code, decimal amount)
    {
        _code = code;
        _amount = amount;
    }

    public string Name => $"{_code} ({_amount:N2} ₺ indirim)";

    public decimal Calculate(decimal subTotal)
        => Math.Min(_amount, subTotal);
}

public static class DiscountStrategyFactory
{
    public static IDiscountStrategy Create(Coupon? coupon, decimal subTotal)
    {
        if (coupon is null || !coupon.IsActive) return new NoDiscountStrategy();
        if (coupon.ExpiryDate < DateTime.Now) return new NoDiscountStrategy();
        if (subTotal < coupon.MinimumCartAmount) return new NoDiscountStrategy();

        return coupon.DiscountType switch
        {
            DiscountType.Percentage => new PercentageDiscountStrategy(coupon.Code, coupon.Value),
            DiscountType.FixedAmount => new FixedAmountDiscountStrategy(coupon.Code, coupon.Value),
            _ => new NoDiscountStrategy()
        };
    }
}
