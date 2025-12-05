using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        public Task<int> CompleteAsync();
        public IGenericRepository<T> Repository<T>() where T : BaseEntity;
    }
}
