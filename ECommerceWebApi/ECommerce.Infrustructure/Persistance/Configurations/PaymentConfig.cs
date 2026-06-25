namespace ECommerce.Infrustructure.Persistance.Configurations
{
    public class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            //PK
            builder.HasKey(p => p.Id);

            //Amount
            builder.Property(p => p.Amount)
                .HasPrecision(18, 2);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Payment_Amount",
                    $"[{nameof(Payment.Amount)}] > 0"
                );
            });

            //Enums
            builder.Property(p => p.PaymentMethod)
                .HasConversion<string>();

            builder.Property(p => p.Status)
                .HasConversion<string>()
                .HasDefaultValue(PaymentStatus.Pending);


            // CreatedAt
            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

        }
    }
}
