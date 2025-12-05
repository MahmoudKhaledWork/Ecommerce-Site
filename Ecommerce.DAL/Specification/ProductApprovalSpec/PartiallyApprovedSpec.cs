using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

public class PartiallyApprovedSpec : BaseSpecification<Product>
{
    public PartiallyApprovedSpec()
        : base(p => p.Approvals.Any(a => a.StatusId == 2))
    {
        AddInclude(p => p.Brand);
        AddInclude(p => p.Category);
        AddInclude(p => p.Approvals);
    }
}
