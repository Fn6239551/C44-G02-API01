using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Service.Specifications;

namespace Persistance.Repositories
{

    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreContext _storeContext;

        public GenericRepository(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }
        public async Task AddAsync(TEntity entity)
        =>await _storeContext.Set<TEntity>().AddAsync(entity);

        public void Delete(TEntity entity)
               => _storeContext.Set<TEntity>().Remove(entity);


        public async Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges)
        => TrackChanges ? await _storeContext.Set<TEntity>().ToListAsync() 
            :await _storeContext.Set<TEntity>().AsNoTracking().ToListAsync();

        public async Task<TEntity> GetByIdAsync(TKey Id)
        => await _storeContext.Set<TEntity>().FindAsync(Id);
        public void Update(TEntity entity)
        =>  _storeContext.Set<TEntity>().Update(entity);

        #region WithSpecifications

      public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_storeContext.Set<TEntity>(), specifications).ToListAsync();
        }

     public  async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_storeContext.Set<TEntity>(), specifications).FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_storeContext.Set<TEntity>(), specifications).CountAsync();
        }
        #endregion
    }
}
