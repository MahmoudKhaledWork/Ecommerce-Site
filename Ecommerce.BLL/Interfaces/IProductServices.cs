using Ecommerce.BLL.Helper;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

namespace Ecommerce.BLL.Interfaces
{
    public interface IProductServices
    {
        public Task<Pagination<Product>> GetFilteredProductsAsync(ProductSpecParams param);
        public Task<IReadOnlyList<Product>> GetMyProducts(int UploaderId);

    }
}
