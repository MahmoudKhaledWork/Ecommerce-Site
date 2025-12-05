using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Specification.ProductSpecification;

namespace Ecommerce.BLL.Services
{
    public class BrandServices : IBrandServices
    {
        private readonly IUnitOfWork unitOfWork;

        public BrandServices(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<int> GetBrandCountWithSpec(int BrandId)
        {
            var Spec = new ProductBrandSpec(BrandId);
            return await unitOfWork.Repository<Product>().GetCountWithSpecAsync(Spec);
        }

        public async Task<IReadOnlyList<Product>> GetProductBrandWithSpec(int BrandId)
        {
            var Spec = new ProductBrandSpec(BrandId);
            return await unitOfWork.Repository<Product>().GetAllWithSpecAsync(Spec);
        }
    }
}
