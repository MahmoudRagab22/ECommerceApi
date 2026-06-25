namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            //PK
            builder.HasKey(x => x.Id);

            // Quantity
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_OrderItem_Quantity", $"[{nameof(OrderItem.Quantity)}] > 0");
            });

            //Price
            builder.Property(oi => oi.Price)
                .HasPrecision(18, 2);

            //Relations 
            builder.HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId).
                OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(oi => oi.OrderId);
            builder.HasIndex(oi => oi.ProductId);
        }
    }
}
