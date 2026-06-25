namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class ApplicationUserConfig : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // FirstName
            builder.Property(u => u.FirstName)
                   .HasMaxLength(100);

            // LastName
            builder.Property(u => u.LastName)
                   .HasMaxLength(100);

            // RefreshTokens relation
            builder.OwnsMany(u => u.RefreshTokens, rt =>
            {
                rt.ToTable("RefreshTokens");

                rt.WithOwner().HasForeignKey("UserId");

                // Shadow PK
                rt.Property<int>("Id");
                rt.HasKey("Id");

                // Token
                rt.Property(r => r.Token)
                  .IsRequired()
                  .HasMaxLength(500);

                // Dates
                rt.Property(r => r.ExpiresOn);
                rt.Property(r => r.CreatedOn);
                rt.Property(r => r.RevokedOn);

                // Unique Token
                rt.HasIndex(r => r.Token).IsUnique();

            });
        }
    }
}
