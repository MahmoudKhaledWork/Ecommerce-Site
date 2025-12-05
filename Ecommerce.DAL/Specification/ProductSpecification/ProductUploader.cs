using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Specification.ProductSpecification
{
    public class ProductUploader : BaseSpecification<Product>
    {
        public ProductUploader(int UploaderId) : base(P => P.AppUserId == UploaderId)
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Category);
        }
    }
}
