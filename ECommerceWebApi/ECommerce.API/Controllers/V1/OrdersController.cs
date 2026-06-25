using Asp.Versioning;
using ECommerce.Application.DTOs.Order;
using ECommerce.Shared.Exceptions;
using System.Security.Claims;

namespace ECommerce.Api.Controllers.V1
{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class OrdersController : VersionControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private string GetUserId()
        {
            return User.FindFirst("uid")?.Value
                 ?? throw new UnauthorizedException("User is unauthorized");
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetUserOrders()
        {
            var userId = GetUserId();

            var orders = await _orderService.GetOrdersByUserAsync(userId);

            return Ok(orders);
        }

        [HttpGet("{orderId:guid}")]
        public async Task<IActionResult> GetOrder(Guid orderId)
        {
            var userId = GetUserId();

            var order = await _orderService.GetOrderAsync(orderId, userId);

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        {
            var userId = GetUserId();

            await _orderService.CreateOrderAsync(userId, request);

            return NoContent(); 
        }

        [HttpPatch("{orderId:guid}/cancel")]
        public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            var userId = GetUserId();

            await _orderService.CancelOrderAsync(orderId, userId);

            return NoContent();
        }
    }
}
