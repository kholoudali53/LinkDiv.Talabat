
namespace LinkDev.Talabat.Infrastructure.Presistence.Data.Config.Base
{
    public class BaseAuditableEntityConfigurations<TEntity, TKey> : BaseEntityConfigurations<TEntity, TKey>
        where TEntity : BaseAuditableEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);
            //builder.Property(e => e.CreatedOn).HasDefaultValue("GETUTCDATE()"); // HasDefaultValue : run this sql only on insert in entity

            //builder.Property(e => e.LastModifiedOn).HasComputedColumnSql("GETUTCDATE()");// HasComputedColumnSql : run this sql on every update in entity

        }
    }
}
