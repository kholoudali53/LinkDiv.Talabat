namespace LinkDev.Talabat.Infrastructure.Persistence.Data.Config
{
    public class ProductConfigurations : BaseAuditableEntityConfigurations<Product, int>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);

            builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);

            builder.Property(e => e.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(e => e.Category).WithMany().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(e => e.Brand).WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
