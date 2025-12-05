namespace Ecommerce.DAL.Entities
{
    public class ProductApproval : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public int StatusId { get; set; }
        public ApprovalStatus Status { get; set; }
        public DateTime ApprovedAt { get; set; }
        public string Role { get; set; }
    }
}
