using AutoMapper;
using ECommerce.Application.DTOs.Shipment;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class ShipmentService : IShipmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ShipmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ShipmentDto> GetShipmentByOrderIdAsync(Guid orderId, string userId)
        {
            var shipment = await _unitOfWork.Shipments.GetWithOrderAsync(orderId);

            if (shipment is null)
                throw new NotFoundException("Shipment", orderId);

            if (shipment.Order.UserId != userId)
                throw new ForbiddenException("You can't access this shipment");

            return _mapper.Map<ShipmentDto>(shipment);
        }

        public async Task CreateShipmentAsync(CreateShipmentDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId)
                    ?? throw new NotFoundException("Order", dto.OrderId);

                if (order.Status != OrderStatus.Paid)
                    throw new BadRequestException("Order must be paid before shipment");

                var existingShipment = await _unitOfWork.Shipments.GetByOrderIdAsync(dto.OrderId);

                if (existingShipment != null)
                    throw new BadRequestException("Shipment already exists for this order");

                var shipment = new Shipment
                {
                    OrderId = dto.OrderId,
                    Address = dto.Address,
                    City = dto.City,
                    Country = dto.Country,
                    Status = ShipmentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Shipments.AddAsync(shipment);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateShipmentStatusAsync(Guid shipmentId, ShipmentStatus status)
        {
            var shipment = await _unitOfWork.Shipments.GetWithOrderAsyncByShipmentId(shipmentId);

            if (shipment is null)
                throw new NotFoundException("Shipment", shipmentId);

            // لو already delivered
            if (shipment.Status == ShipmentStatus.Delivered)
                throw new BadRequestException("Shipment already delivered");

            // ❌ منع skip من Pending → Delivered
            if (shipment.Status == ShipmentStatus.Pending && status == ShipmentStatus.Delivered)
                throw new BadRequestException("Shipment must be shipped first");

            shipment.Status = status;

            // ✅ sync مع order بشكل صح
            switch (status)
            {
                case ShipmentStatus.Shipped:
                    shipment.Order.Status = OrderStatus.Shipped;
                    break;

                case ShipmentStatus.Delivered:
                    shipment.Order.Status = OrderStatus.Delivered;
                    break;
            }

            _unitOfWork.Shipments.Update(shipment);

            await _unitOfWork.SaveAsync();
        }
    }
}
