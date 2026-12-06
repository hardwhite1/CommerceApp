using CommerceApp.Contracts.Carts;
using CommerceApp.DTOs.Cart;
using Microsoft.AspNetCore.Mvc;
using CommercialApp.DTOs.Cart;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace CommerceApp.Controllers.Carts
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.GetOrCreateCart(GetUserId());

            return Ok(cart);
        }

        [HttpGet("{cartId}")]
        public async Task<IActionResult> GetCartById(int cartId)
        {
            var cart = await _cartService.GetCartById(cartId, GetUserId());

            return cart == null ? NotFound() :  Ok(cart);
        }

        // [HttpPost]
        // public async Task<IActionResult> CreateCart()
        // {
        //     var cart = await _cartService.CreateCart();

        //     return CreatedAtAction(nameof(GetCartById), new { cartId = cart.Id }, cart);
        // }

        [HttpPost("{cartId}/items")]
        public async Task<IActionResult> AddItem(int cartId, AddCartItemDto dto)
        {
            var cart = await _cartService.AddItem(cartId, GetUserId(), dto.ProductId, dto.Quantity);
            return CreatedAtAction(
                nameof(GetCartById),
                new{cartId = cart.Id}, cart
            );
        }

        [HttpPut("{cartId}/items/{productId}")]
        public async Task<IActionResult> UpdateCart(int cartId, int productId, [FromBody] UpdateCartItemQuantityDto dto)
        {
            var cart = await _cartService.UpdateItemQuantity(cartId, GetUserId(), productId, dto.Quantity);
            
            return cart == null ? NotFound() : Ok(cart);

        }

        [HttpDelete("{cartId}/items/{productId}")]
        public async Task<IActionResult> RemoveItem(
            int cartId, int productId)
        {
            var removed = await _cartService.RemoveItem(cartId, GetUserId(), productId);

            return removed ? NoContent() : NotFound();
        }

        [HttpDelete("{cartId}/items")]
        public async Task<IActionResult> ClearCart(int cartId)
        {
            var cleared = await _cartService.ClearCart(cartId, GetUserId());

            return cleared ? NoContent() : NotFound();
        }

        [HttpGet("{cartId}/items")]
        public async Task<IActionResult> GetCartItems(int cartId)
        {
            var cartItems = await _cartService.GetCartItems(cartId, GetUserId());

            return Ok(cartItems);
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException
            ("Authenticated user ID could not be determined.");
        }
    }
}
