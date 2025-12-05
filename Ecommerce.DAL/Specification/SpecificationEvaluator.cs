using Ecommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DAL.Specification
{
    public static class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> InputQuery, ISpecification<T> spec)
        {
            var Query = InputQuery;
            if (spec.Criteria != null)
            {
                Query = Query.Where(spec.Criteria);
            }
            if (spec.OrderBy != null)
            {
                Query = Query.OrderBy(spec.OrderBy);
            }
            else if (spec.OrderByDesc != null)
            {
                Query = Query.OrderByDescending(spec.OrderByDesc);
            }
            if (spec.IsPaginationEnabled)
            {
                Query = Query.Skip(spec.Skip).Take(spec.Take);
            }

            Query = spec.Includes.Aggregate(Query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));
            Query = spec.IncludeExpressions.Aggregate(Query, (current, include) => include(current));
            return Query;
        }
    }
}
