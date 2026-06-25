
namespace ECommerce.Domain.Entities
{
    public sealed class Cart
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = default!;
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    }
}
