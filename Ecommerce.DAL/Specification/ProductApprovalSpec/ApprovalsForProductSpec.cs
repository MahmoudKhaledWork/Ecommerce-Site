using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

public class ApprovalsForProductSpec : BaseSpecification<ProductApproval>
{
    public ApprovalsForProductSpec(int productId)
        : base(P => P.ProductId == productId)
    {
        AddInclude(P => P.Status);
        AddInclude(P => P.AppUser);
        AddOrderByDesc(P => P.ApprovedAt);
    }
}
