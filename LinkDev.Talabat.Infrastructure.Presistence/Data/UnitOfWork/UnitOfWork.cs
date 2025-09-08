using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Infrastructure.Persistence.Data.Repositories;
using LinkDev.Talabat.Infrastructure.Presistence.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _context;
        private Hashtable _repositories; // to store repos we create it once and use it many times

        public UnitOfWork(StoreDbContext context)
        {
            _context = context;
            _repositories = new Hashtable();
        }
        
        public IGenericRepositories<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>
            where TKey : IEquatable<TKey>
        {
            var type = typeof(TEntity).Name; // to get the name of entity we want to create repo for it
            if (!_repositories.ContainsKey(type)) // if repo not created before
            {
                var repository = new GenericRepositories<TEntity, TKey>(_context); // create repo
                _repositories.Add(type, repository); // add it to hashtable
            }

            return _repositories[type] as IGenericRepositories<TEntity, TKey>; // func return obj and i want to generic repo so i cast it
        }
        public async ValueTask DisposeAsync() => await _context.DisposeAsync(); 

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    }
}
