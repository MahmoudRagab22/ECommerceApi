namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            //Primary Key
            builder.HasKey(c => c.Id);

            //Name
            builder.Property(c => c.Name)
                .HasMaxLength(100);
        }
    }
}
