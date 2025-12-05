using Ecommerce.PL.ViewModels.Products;

public class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string BrandName { get; set; }
    public string CategoryName { get; set; }
    public string ImageUrl { get; set; }
    public List<ProductApprovalViewModel> Approvals { get; set; } = new();
    public bool AdminApproved { get; set; }
    public bool LeaderApproved { get; set; }
    public bool CoLeaderApproved { get; set; }
    public bool CanApprove { get; set; }
}
