using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Specification.ProductSpecification
{
    public class ProductBrandSpec : BaseSpecification<Product>
    {
        public ProductBrandSpec(int BrandId) : base(P => P.BrandId == BrandId)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Category);
        }
    }
}
