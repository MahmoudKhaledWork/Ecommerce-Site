using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

public class FullyApprovedSpec : BaseSpecification<Product>
{
    public FullyApprovedSpec(int productId)
        : base(p =>
            p.Id == productId &&
            p.Approvals.Any(a => a.Role == "Leader" && a.StatusId == 2) &&
            p.Approvals.Any(a => a.Role == "CoLeader" && a.StatusId == 2) &&
            p.Approvals.Any(a => a.Role == "Admin" && a.StatusId == 2)
        )
    {
        AddInclude(p => p.Brand);
        AddInclude(p => p.Category);
        AddInclude(p => p.Approvals);
    }
}
