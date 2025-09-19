using Microsoft.EntityFrameworkCore;
using WebAppLab.SharedKernel.Specifications;

namespace WebAppLab.Infrastructure.Data;

public static class SpecificationEvaluator<TEntity> where TEntity : class
{
    public static IQueryable<TEntity> GetQuery(
        IQueryable<TEntity> inputQuery,
        ISpecification<TEntity> specification)
    {
        var query = inputQuery;

        // Apply base criteria
        if(specification.BaseCriteria != null)
        {
            query = query.Where(specification.BaseCriteria);
        }

        // Apply criteria (WHERE clause).
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        // Apply includes (eager loading) from Expression<Func<T, object>>
        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

        // Apply string-based includes
        query = specification.IncludeStrings.Aggregate(query, (current, includeString) => current.Include(includeString));

        // Apply sorting expressions sequentially (OrderBy then ThenBy)
        if (specification.OrderBys.Any())
        {
            IOrderedQueryable<TEntity> orderedQuery = null;
            bool isFirstSort = true;

            foreach (var orderExp in specification.OrderBys)
            {
                if (isFirstSort)
                {
                    orderedQuery = orderExp.IsDescending
                        ? query.OrderByDescending(orderExp.KeySelector)
                        : query.OrderBy(orderExp.KeySelector);
                    isFirstSort = false;
                }
                else
                {
                    orderedQuery = orderExp.IsDescending
                        ? orderedQuery.ThenByDescending(orderExp.KeySelector)
                        : orderedQuery.ThenBy(orderExp.KeySelector);
                }
            }
            query = orderedQuery;
        }

        // Apply distinct
        if (specification.IsDistinct)
        {
            query = query.Distinct();
        }

        // Apply pagination.
        // Note: Pagination should always be applied last, after all other filters and sorts.
        if (specification.IsPagingEnabled)
        {
            query = query.Skip(specification.Skip).Take(specification.Take);
        }

        return query;
    }
    
    public static IQueryable<TEntity> GetQueryForCount(
        IQueryable<TEntity> inputQuery,
        ISpecification<TEntity> specification)
    {
        var query = inputQuery;

        // Only apply criteria for counting
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        // Apply distinct if it's relevant for counting distinct entities matching criteria
        if (specification.IsDistinct)
        {
            query = query.Distinct();
        }

        // No need for includes, orderings, or paging for a simple count
        return query;
    }
}

