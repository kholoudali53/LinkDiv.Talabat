
namespace LinkDev.Talabat.Infrastructure.Persistence.Data.Config
{
    public class ProductBrandConfigurations : BaseAuditableEntityConfigurations<ProductBrand, int>
    {
        public override void Configure(EntityTypeBuilder<ProductBrand> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        }
    }
}
