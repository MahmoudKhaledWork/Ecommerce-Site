using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Specification.ProductSpecification
{
    public class ProductCountSpec : BaseSpecification<Product>
    {
        public ProductCountSpec(ProductSpecParams param) : base
            (
            P =>
            (string.IsNullOrEmpty(param.Search) || P.Name.ToLower().Contains(param.Search.ToLower()))
            &&
            (!param.BrandId.HasValue || P.BrandId == param.BrandId)
            &&
            (!param.CategoryId.HasValue || P.CategoryId == param.CategoryId)
            )
        {

        }
    }
}