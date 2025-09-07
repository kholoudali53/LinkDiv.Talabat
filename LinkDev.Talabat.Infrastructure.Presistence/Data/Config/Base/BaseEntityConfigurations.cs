
namespace LinkDev.Talabat.Infrastructure.Presistence.Data.Config.Base
{
    public class BaseEntityConfigurations<TEntity, TKey> : IEntityTypeConfiguration<TEntity> 
        where TEntity : BaseEntity<TKey> 
        where TKey : IEquatable<TKey>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property(e => e.id).ValueGeneratedOnAdd();
        }
    }
}
