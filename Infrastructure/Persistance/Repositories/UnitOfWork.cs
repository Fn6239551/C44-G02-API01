using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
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
        private readonly Dictionary<string, object> _Repositories = [];
        public UnitOfWork(StoreContext storeContext) {
            _storeContext = storeContext;
            _Repositories = new();
        }
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var TypeName = typeof(TEntity).Name; 
            if (_Repositories.TryGetValue(TypeName, out object? value))

                return (IGenericRepository<TEntity, Tkey>)value;
            else
            {
              
                var Repo = new GenericRepository<TEntity, Tkey>(_storeContext);
                   _Repositories["TypeName"] = Repo;
              
                return Repo;
            }
        }
        public async Task<int> SaveChangesAsync()
        =>await _storeContext.SaveChangesAsync();
    }
}
