using DesignPatternOrgani.Models;

namespace DesignPatternOrgani.Business.Services;

public interface ICartService
{
    Task<CartViewModel> GetCartAsync();
    Task<CartOperationResult> AddToCartAsync(int productId, int quantity);
    Task<CartOperationResult> UpdateQuantityAsync(int cartItemId, int quantity);
    Task<CartOperationResult> RemoveAsync(int cartItemId);
    Task<CartOperationResult> ApplyCouponAsync(string code);
    Task<CartOperationResult> RemoveCouponAsync();
    Task ClearAsync();
    Task<CartOperationResult> ClearCartAsync();
}
