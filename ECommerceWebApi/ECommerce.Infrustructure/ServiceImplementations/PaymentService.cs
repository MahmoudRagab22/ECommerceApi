using AutoMapper;
using ECommerce.Application.Dto;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaymentDto> GetPaymentByOrderIdAsync(Guid orderId, string userId)
        {
            var payment = await _unitOfWork.Payments.GetByOrderIdWithOrderAsync(orderId);

            if (payment is null)
                throw new NotFoundException("Payment", orderId);

            if (payment.Order.UserId != userId)
                throw new ForbiddenException("You can't access this payment");

            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task CreatePaymentAsync(string userId, CreatePaymentDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId)
                    ?? throw new NotFoundException("Order", dto.OrderId);

                if (order.UserId != userId)
                    throw new ForbiddenException("You can't pay this order");

                if (order.Status != OrderStatus.Pending)
                    throw new BadRequestException("Order is not eligible for payment");

                var existingPayment = await _unitOfWork.Payments.GetByOrderIdAsync(dto.OrderId);

                if (existingPayment is not null && existingPayment.Status == PaymentStatus.Completed)
                    throw new BadRequestException("Order already paid");

                var payment = new Payment
                {
                    OrderId = order.Id,
                    PaymentMethod = dto.PaymentMethod,
                    Amount = order.TotalPrice,
                    Status = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Payments.AddAsync(payment);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var payment = await _unitOfWork.Payments.GetWithOrderAsync(paymentId);

                if (payment is null)
                    throw new NotFoundException("Payment", paymentId);

                if (payment.Status == PaymentStatus.Completed)
                    throw new BadRequestException("Payment already completed");

                // ❌ لو already failed
                if (payment.Status == PaymentStatus.Failed)
                    throw new BadRequestException("Payment already failed");

                // ❌ منع invalid transitions
                if (payment.Status == PaymentStatus.Pending &&
                    status != PaymentStatus.Completed &&
                    status != PaymentStatus.Failed)
                {
                    throw new BadRequestException("Invalid payment status transition");
                }

                payment.Status = status;

                if (status == PaymentStatus.Completed)
                {
                    payment.Order.Status = OrderStatus.Paid;
                }
                else if (status == PaymentStatus.Failed)
                {
                    payment.Order.Status = OrderStatus.Pending;
                }

                _unitOfWork.Payments.Update(payment);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
