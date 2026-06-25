namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class ShipmentConfig : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            //PK
            builder.HasKey(s => s.Id);

            // Address
            builder.Property(s => s.Address)
                   .HasMaxLength(500);

            builder.Property(s => s.City)
                   .HasMaxLength(100);

            builder.Property(s => s.Country)
                   .HasMaxLength(100);

            // Enum
            builder.Property(s => s.Status)
                   .HasConversion<string>()
                   .HasDefaultValue(ShipmentStatus.Pending);

            // CreatedAt
            builder.Property(s => s.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            //Indexes
            // one-to-one مع Order
            builder.HasIndex(s => s.OrderId)
                   .IsUnique();
        }
    }
}
