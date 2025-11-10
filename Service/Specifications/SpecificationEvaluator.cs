using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using Microsoft.EntityFrameworkCore;

namespace Service.Specifications
{
    public class SpecificationEvaluator
    {


        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(
            IQueryable<TEntity> inputQuery,
            ISpecifications<TEntity, TKey> specifications)
            where TEntity : BaseEntity<TKey>  
        {
            var query = inputQuery;

            if (specifications.Criteria != null)
                query = query.Where(specifications.Criteria);
           
            if (specifications.OrderBy != null)
                query = query.OrderBy(specifications.OrderBy);

            if (specifications.OrderByDescending != null)
                query = query.OrderByDescending(specifications.OrderByDescending);

            if (specifications.IsPagingEnabled)
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }
           // query = specifications.Includes.Aggregate(query, (current, include) => current.Include(include));
            if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count > 0)
            {
                query = specifications.IncludeExpressions.Aggregate(query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));
            }
            return query;
        }
    }
}
