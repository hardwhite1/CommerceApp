using CommerceApp.DTOs.Cart;

namespace CommerceApp.Contracts.Carts
{
    public interface ICartService
    {
        Task<CartDto> GetOrCreateCart(string userId);
        Task<CartDto?> GetCartById(int cartId, string userId);
        Task<CartDto> AddItem(int cartId, string userId, int productId, int quantity);
        Task<CartDto?> UpdateItemQuantity(int cartId, string userId, int productId, int quantity);
        Task<bool> RemoveItem(int cartId, string userId, int productId);
        Task<bool> ClearCart(int cartId, string userId);
        Task<IEnumerable<CartItemDto>> GetCartItems(int cartId, string userId);
        
    }
}