namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            //PK
            builder.HasKey(o => o.Id);

            //TotalPrice
            builder.Property(o => o.TotalPrice)
                .HasPrecision(18, 2);

            //CreatedAt
            builder.Property(o => o.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            //Status
            builder.Property(o => o.Status)
                .HasConversion<string>()
                .HasDefaultValue(OrderStatus.Pending);

            //Relations
            builder.HasOne(o=>o.User)
                .WithMany()
                .HasForeignKey(o=>o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Payment)
               .WithOne(p => p.Order)
               .HasForeignKey<Payment>(p => p.OrderId)
               .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(o => o.Shipment)
                   .WithOne(s => s.Order)
                   .HasForeignKey<Shipment>(s => s.OrderId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            //Indexes
            builder.HasIndex(o => o.UserId);
            builder.HasIndex(o => o.CreatedAt);
        }
    }
}
