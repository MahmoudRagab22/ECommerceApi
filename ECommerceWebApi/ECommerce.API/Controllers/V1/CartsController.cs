using Asp.Versioning;
using ECommerce.Application.DTOs.Cart;
using ECommerce.Shared.Exceptions;
using System.Security.Claims;

namespace ECommerce.Api.Controllers.V1
{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class CartsController : VersionControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private string GetUserId()
        {
            return User.FindFirst("uid")?.Value
                ?? throw new UnauthorizedException("User is unauthorized");
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();

            var cart = await _cartService.GetCartByUserIdAsync(userId);

            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto request)
        {
            var userId = GetUserId();

            await _cartService.AddItemAsync(userId, request);

            return NoContent();
        }

        [HttpDelete("items/{cartItemId:guid}")]
        public async Task<IActionResult> RemoveItem(Guid cartItemId)
        {
            var userId = GetUserId();

            await _cartService.RemoveItemAsync(userId, cartItemId);

            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserId();

            await _cartService.ClearCartAsync(userId);

            return NoContent();
        }
    }
}