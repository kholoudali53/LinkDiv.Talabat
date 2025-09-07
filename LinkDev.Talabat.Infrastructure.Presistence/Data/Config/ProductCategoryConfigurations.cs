namespace LinkDev.Talabat.Infrastructure.Persistence.Data.Config
{
    public class ProductCategoryConfigurations : BaseAuditableEntityConfigurations<ProductCategory, int>
    {
        public override void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        }
    }
}
