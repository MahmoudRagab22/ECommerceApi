using ECommerce.Application.Dto;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> GetPaymentByOrderIdAsync(Guid orderId, string userId);
        Task CreatePaymentAsync(string userId, CreatePaymentDto createPaymentDto);
        Task UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status);
    }
}
