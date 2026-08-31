namespace DesignPatternOrgani.Entities.Enums
{
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Shipped = 2,
        Delivered = 3,
        Cancelled = 4
    }

    public enum DiscountType
    {
        Percentage = 0,
        FixedAmount = 1
    }

    public enum AppLogLevel
    {
        Info = 0,
        Warning = 1,
        Error = 2
    }
}
