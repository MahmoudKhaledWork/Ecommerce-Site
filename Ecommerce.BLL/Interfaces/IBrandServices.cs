using Ecommerce.DAL.Entities;

namespace Ecommerce.BLL.Interfaces
{
    public interface IBrandServices
    {
        public Task<int> GetBrandCountWithSpec(int BrandId);
        public Task<IReadOnlyList<Product>> GetProductBrandWithSpec(int BrandId);
    }
}
