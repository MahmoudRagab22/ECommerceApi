namespace ECommerce.Infrustructure.ServiceImplementations
{
    using AutoMapper;
    using ECommerce.Application.DTOs.Order;

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(string userId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByUserAsync(userId);

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetOrderAsync(Guid orderId, string userId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId);

            if (order is null)
                throw new NotFoundException("Order", orderId);

            if (order.UserId != userId)
                throw new ForbiddenException("You can't access this order");

            return _mapper.Map<OrderDto>(order);
        }

        public async Task CreateOrderAsync(string userId, CreateOrderDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 🔥 1. هات الكارت
                var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);

                if (cart is null || !cart.CartItems.Any())
                    throw new BadRequestException("Cart is empty");

                var order = new Order
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    OrderItems = new List<OrderItem>()
                };

                decimal totalPrice = 0;

                // 🔥 2. لف على الكارت
                foreach (var item in cart.CartItems)
                {
                    var product = item.Product;

                    // stock check
                    if (product.QuantityInStock < item.Quantity)
                        throw new BadRequestException($"Not enough stock for {product.Name}");

                    // خصم stock
                    product.QuantityInStock -= item.Quantity;
                    _unitOfWork.Products.Update(product);

                    // snapshot
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        Price = product.Price
                    });

                    totalPrice += product.Price * item.Quantity;
                }

                order.TotalPrice = totalPrice;

                // 🔥 3. Save Order
                await _unitOfWork.Orders.AddAsync(order);

                // 🔥 4. امسح الكارت
                _unitOfWork.CartItems.RemoveRange(cart.CartItems);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task CancelOrderAsync(Guid orderId, string userId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId);

            if (order is null)
                throw new NotFoundException("Order", orderId);

            if (order.UserId != userId)
                throw new ForbiddenException("You can't cancel this order");

            // ❌ ممنوع إلغاء لو اتشحن أو اتسلم
            if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                throw new BadRequestException("Order cannot be cancelled");

            // 🔥 رجع stock
            foreach (var item in order.OrderItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                if (product != null)
                {
                    product.QuantityInStock += item.Quantity;
                    _unitOfWork.Products.Update(product);
                }
            }

            order.Status = OrderStatus.Cancelled;

            await _unitOfWork.SaveAsync();
        }

    }
}
