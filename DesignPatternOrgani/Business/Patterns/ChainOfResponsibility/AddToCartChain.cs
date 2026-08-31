using DesignPatternOrgani.DataAccess.UnitOfWork;

namespace DesignPatternOrgani.Business.Patterns.ChainOfResponsibility;

public interface IAddToCartChain
{
    Task<AddToCartContext> ExecuteAsync(AddToCartContext context);
}

public class AddToCartChain : IAddToCartChain
{
    private readonly IUnitOfWork _uow;

    public AddToCartChain(IUnitOfWork uow) => _uow = uow;

    public async Task<AddToCartContext> ExecuteAsync(AddToCartContext context)
    {
        var first = new ProductExistsHandler(_uow);

        first.SetNext(new QuantityValidationHandler())
             .SetNext(new CartResolveHandler(_uow))
             .SetNext(new MaxOrderQuantityHandler())
             .SetNext(new StockAvailabilityHandler())
             .SetNext(new CartCapacityHandler());

        await first.HandleAsync(context);
        return context;
    }
}
