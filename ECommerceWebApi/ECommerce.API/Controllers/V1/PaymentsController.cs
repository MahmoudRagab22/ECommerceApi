using Asp.Versioning;
using ECommerce.Application.Dto;
using ECommerce.Application.DTOs.Payment;
using ECommerce.Shared.Exceptions;
using System.Security.Claims;

namespace ECommerce.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class PaymentsController : VersionControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        private string GetUserId()
        {
            return User.FindFirst("uid")?.Value
                ?? throw new UnauthorizedException("User is unauthorized");
        }

        // 🔥 user يشوف payment بتاعه
        [HttpGet("order/{orderId:guid}")]
        public async Task<IActionResult> GetPayment(Guid orderId)
        {
            var userId = GetUserId();

            var payment = await _paymentService.GetPaymentByOrderIdAsync(orderId, userId);

            return Ok(payment);
        }

        // 🔥 user يعمل payment (create intent)
        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto request)
        {
            var userId = GetUserId();

            await _paymentService.CreatePaymentAsync(userId, request);

            return NoContent();
        }

        // 🔥 admin بس اللي يغير status
        [HttpPatch("{paymentId:guid}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(Guid paymentId, [FromBody] UpdatePaymentStatusDto dto)
        {
            await _paymentService.UpdatePaymentStatusAsync(paymentId, dto.Status);

            return NoContent();
        }
    }
}
