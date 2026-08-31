namespace DesignPatternOrgani.Business.Patterns.ChainOfResponsibility;

public interface IAddToCartHandler
{
    IAddToCartHandler SetNext(IAddToCartHandler next);

    Task HandleAsync(AddToCartContext context);
}

public abstract class AddToCartHandlerBase : IAddToCartHandler
{
    private IAddToCartHandler? _next;

    public IAddToCartHandler SetNext(IAddToCartHandler next)
    {
        _next = next;
        return next;
    }

    public async Task HandleAsync(AddToCartContext context)
    {
        var canContinue = await ProcessAsync(context);

        if (!canContinue)
            return;

        if (_next is not null)
            await _next.HandleAsync(context);
    }

    protected abstract Task<bool> ProcessAsync(AddToCartContext context);
}
