using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

namespace Ecommerce.DAL.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        public Task AddAsync(T entity);
        public void Update(T entity);
        public void Delete(T entity);

        public Task<T> GetByIdAsync(int id);
        public Task<IReadOnlyList<T>> GetAllAsync();

        public Task<T> GetEntityWithSpecAsync(ISpecification<T> spec);
        public Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec);
        public Task<int> GetCountWithSpecAsync(ISpecification<T> spec);
    }
}
