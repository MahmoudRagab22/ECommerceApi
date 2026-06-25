using AutoMapper;
using ECommerce.Application.DTOs.Cart;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartDto> GetCartByUserIdAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);

            if (cart is null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CartItems = new List<CartItem>()
                };
            }  

            return _mapper.Map<CartDto>(cart);
        }

        public async Task AddItemAsync(string userId, AddCartItemDto dto)
        {

            // 2. Get cart WITH items
            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);

            if (cart is null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveAsync();
            }

            // 3. Get product
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId)
                ?? throw new NotFoundException("Product", dto.ProductId);

            // 4. Ensure CartItems مش null
            cart.CartItems ??= new List<CartItem>();

            // 5. Check existing item
            var existingItem = cart.CartItems
                .FirstOrDefault(x => x.ProductId == dto.ProductId);

            // 6. Calculate new quantity (🔥 fix مهم)
            var newQuantity = dto.Quantity;

            if (existingItem != null)
                newQuantity += existingItem.Quantity;

            // 7. Check stock 
            if (newQuantity > product.QuantityInStock)
                throw new BadRequestException("Not enough stock.");

            // 8. Update or Add
            if (existingItem != null)
            {
                existingItem.Quantity = newQuantity;
                _unitOfWork.CartItems.Update(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    CartId = cart.Id
                };

                await _unitOfWork.CartItems.AddAsync(cartItem);
            }

            // 9. Save مرة واحدة بس ✔️
            await _unitOfWork.SaveAsync();
        }

        public async Task RemoveItemAsync(string userId, Guid cartItemId)
        {
            // 1. Get item WITH cart
            var item = await _unitOfWork.CartItems.GetWithCartAsync(cartItemId);

            if (item is null)
                throw new NotFoundException("CartItem", cartItemId);

            // 2. Security check 🔥
            if (item.Cart.UserId != userId)
                throw new ForbiddenException("You can't remove this item");

            // 3. Remove
            _unitOfWork.CartItems.Remove(item);

            await _unitOfWork.SaveAsync();
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);

            if (cart is null)
                return; // مفيش cart = خلاص

            if (cart.CartItems == null || !cart.CartItems.Any())
                return;

            _unitOfWork.CartItems.RemoveRange(cart.CartItems);

            await _unitOfWork.SaveAsync();
        }
    }
}
