
namespace ECommerce.Application.RepositoryInterfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetByOrderIdAsync(Guid orderId);
        Task<Payment?> GetWithOrderAsync(Guid paymentId);
        Task<Payment?> GetByOrderIdWithOrderAsync(Guid orderId);
    }
}
