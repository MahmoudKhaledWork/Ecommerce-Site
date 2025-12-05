using System.Linq.Expressions;

namespace Ecommerce.DAL.Specification
{
    public interface ISpecification<T>
    {
        Expression<Func<T, bool>> Criteria { get; }
        Expression<Func<T, object>> OrderBy { get; }
        Expression<Func<T, object>> OrderByDesc { get; }
        List<Expression<Func<T, object>>> Includes { get; }
        List<Func<IQueryable<T>, IQueryable<T>>> IncludeExpressions { get; }

        int Take { get; }
        int Skip { get; }
        bool IsPaginationEnabled { get; }
    }
}
