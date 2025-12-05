using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Specification.ProductApprovalSpec
{
    public class ExistingApprovalSpec : BaseSpecification<ProductApproval>
    {
        public ExistingApprovalSpec(int productId, string role) : base(P => P.ProductId == productId && P.Role == role)
        {

        }
    }
}
