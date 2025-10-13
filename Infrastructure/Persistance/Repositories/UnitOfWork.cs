using Domain.Contracts;
using Domain.Entities;
using Persistance.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _storeContext;
        private readonly ConcurrentDictionary<Type, object> _repositories = [] ;
        public UnitOfWork(StoreContext storeContext) {
            _storeContext = storeContext;
            _repositories = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        { 
        //    var typeName = typeof(TEntity).Name;
        //    if (!_repositories.ContainsKey(typeName))
        //        return (IGenericRepository<TEntity, TKey>)_repositories[typeName];

        //    var repositoryInstance = new GenericRepository<TEntity, TKey>(_storeContext);
        //    _repositories.GetOrAdd(typeName, repositoryInstance);
        //    return repositoryInstance;
        return (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(typeof(TEntity), 
            _ => new GenericRepository<TEntity, TKey>(_storeContext));
        }

        public async Task<int> SaveChangesAsync()
        =>await _storeContext.SaveChangesAsync();
    }
}
