using Ecommerce.DAL.Context;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;

namespace Ecommerce.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EcommerceDbContext _context;
        private readonly Dictionary<Type, object> _Repo;

        public UnitOfWork(EcommerceDbContext context)
        {
            _context = context;
            _Repo = new Dictionary<Type, object>();
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public ValueTask DisposeAsync()
        {
            return _context.DisposeAsync();
        }

        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var type = typeof(T);
            if (!_Repo.ContainsKey(type))
            {
                _Repo.Add(type, new GenericRepository<T>(_context));
            }
            return (IGenericRepository<T>)_Repo[type];
        }
    }
}
