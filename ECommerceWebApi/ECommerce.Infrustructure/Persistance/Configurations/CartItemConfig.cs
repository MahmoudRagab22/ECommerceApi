namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class CartItemConfig : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            //PK
            builder.HasKey(ci => ci.Id);

            // Quantity constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_CartItem_Quantity",
                    $"[{nameof(CartItem.Quantity)}] > 0"
                );
            });

            //Relations
            builder.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            //Indexes
            // منع تكرار نفس المنتج في نفس الكارت
            builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
                   .IsUnique();

            builder.HasIndex(ci => ci.CartId);
            builder.HasIndex(ci => ci.ProductId);
        }
    }
}
