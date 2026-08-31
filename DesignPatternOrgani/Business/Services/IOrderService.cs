using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public interface IOrderService
{
    Task<OrderResultVm> CreateOrderAsync(CheckoutViewModel model);
}
