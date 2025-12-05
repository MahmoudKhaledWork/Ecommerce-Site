using AutoMapper;
using Ecommerce.BLL.Helper;
using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Specification;
using Ecommerce.DAL.Specification.ProductSpecification;

namespace Ecommerce.BLL.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Pagination<Product>> GetFilteredProductsAsync(ProductSpecParams param)
        {
            var FilterSpec = new ProductFiltrationSpec(param);
            var CountSpec = new ProductCountSpec(param);

            var FilterdProducts = await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(FilterSpec);
            var CountedProducts = await _unitOfWork.Repository<Product>().GetCountWithSpecAsync(CountSpec);

            return new Pagination<Product>
            {
                Items = FilterdProducts,
                ItemsCount = CountedProducts,
                PageIndex = param.PageIndex,
                PageSize = param.PageSize,
            };
        }
        public async Task<IReadOnlyList<Product>> GetMyProducts(int UploaderId)
        {
            var Spec = new ProductUploader(UploaderId);
            return await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(Spec);
        }
    }
}
