namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Primary Key
            builder.HasKey(p => p.Id);

            // Name
            builder.Property(p => p.Name)
                .HasMaxLength(200);

            // Description
            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            //QuantityInStock Constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Product_Stock", $"[{nameof(Product.QuantityInStock)}] >= 0");
            });

            //IsDeleted
            builder.HasQueryFilter(p => !p.IsDeleted);

            // Price
            builder.Property(p => p.Price)
                .HasPrecision(18, 2);

            //Image
            builder.Property(p => p.Image)
                .HasMaxLength(200);

            // Relations
            builder.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
