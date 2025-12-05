using Ecommerce.DAL.Entities;
using System.Linq.Expressions;

namespace Ecommerce.DAL.Specification
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; private set; }
        public Expression<Func<T, object>> OrderBy { get; private set; }
        public Expression<Func<T, object>> OrderByDesc { get; private set; }
        public List<Expression<Func<T, object>>> Includes { get; private set; } = new();
        public List<Func<IQueryable<T>, IQueryable<T>>> IncludeExpressions { get; private set; } = new();

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginationEnabled { get; private set; }

        public BaseSpecification()
        {

        }
        public BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }
        protected void AddInclude(Expression<Func<T, object>> include)
        {
            Includes.Add(include);
        }
        // Add complex include with full EF support
        protected void AddInclude(Func<IQueryable<T>, IQueryable<T>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        protected void AddOrderBy(Expression<Func<T, object>> orderBy)
        {
            OrderBy = orderBy;
        }
        protected void AddOrderByDesc(Expression<Func<T, object>> orderByDesc)
        {
            OrderByDesc = orderByDesc;
        }
        protected void ApplyPagination(int skip, int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }

    }
}
