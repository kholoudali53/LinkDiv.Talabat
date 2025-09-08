using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Infrastructure.Presistence.Data;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data.Repositories
{
    public class GenericRepositories<TEntity, TKey> : IGenericRepositories<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
    where TKey : IEquatable<TKey>
    {
        private readonly StoreDbContext _context;

        public GenericRepositories(StoreDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false) =>
            withTracking? await _context.Set<TEntity>().ToListAsync() : await _context.Set<TEntity>().AsNoTracking().ToListAsync();

        public async Task<TEntity?> GetAsync(TKey id) =>  await _context.Set<TEntity>().FindAsync(id);

        public async Task AddAsync(TEntity entity) => await _context.Set<TEntity>().AddAsync(entity);

        public void Delete(TEntity entity) => _context.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => _context.Set<TEntity>().Update(entity);
    }
}
