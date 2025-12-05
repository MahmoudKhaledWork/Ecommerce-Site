using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Specification;

public class RejectedSpec : BaseSpecification<Product>
{
    public RejectedSpec(int productId)
        : base(p => p.Approvals.Any(a => a.StatusId == 3) && p.Id == productId  )
    {
        AddInclude(p => p.Brand);
        AddInclude(p => p.Category);
        AddInclude(p => p.Approvals);
    }
}
