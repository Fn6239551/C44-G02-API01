using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        protected BaseSpecification(Expression <Func<TEntity,bool>> CriteraExpression)
        {
            Criteria = CriteraExpression;
        }
        public Expression<Func<TEntity, bool>>? Criteria { get; private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity, object>> OrderBy {  get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending {  get; private set; }

        protected void AddOrderBy(Expression<Func<TEntity, object>> odorByExp) => OrderBy = odorByExp;

        protected void AddOrderByDescending(Expression<Func<TEntity, object>>orderByDescendingExp)=> OrderByDescending=orderByDescendingExp;

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPagingEnabled { get;  set; }

        protected  void ApplyPagination (int PageSize,int PageIndex)
        {
            IsPagingEnabled = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;     
        }
        protected void AddInclude(Expression<Func<TEntity, object>> includeExpressions)
        {
            IncludeExpressions.Add(includeExpressions);
        }
       

    }
}
