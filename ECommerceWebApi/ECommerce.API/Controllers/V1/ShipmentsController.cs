using Asp.Versioning;
using ECommerce.Application.DTOs.Shipment;
using ECommerce.Shared.Exceptions;
using System.Security.Claims;

namespace ECommerce.Api.Controllers.V1
{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class ShipmentsController : VersionControllerBase
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        private string GetUserId()
        {
            return User.FindFirst("uid")?.Value
               ?? throw new UnauthorizedException("User is unauthorized");
        }

        // 🔥 user يشوف shipment بتاعه
        [HttpGet("order/{orderId:guid}")]
        public async Task<IActionResult> GetShipment(Guid orderId)
        {
            var userId = GetUserId();

            var shipment = await _shipmentService.GetShipmentByOrderIdAsync(orderId, userId);

            return Ok(shipment);
        }

        // 🔥 admin بس يعمل shipment
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateShipment([FromBody] CreateShipmentDto request)
        {
            var userId = GetUserId(); // optional حسب design

            await _shipmentService.CreateShipmentAsync(request);

            return NoContent();
        }

        // 🔥 admin بس يغير status
        [HttpPatch("{shipmentId:guid}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(Guid shipmentId, [FromBody] UpdateShipmentStatusDto request)
        {
            await _shipmentService.UpdateShipmentStatusAsync(shipmentId, request.Status);

            return NoContent();
        }
    }
}
