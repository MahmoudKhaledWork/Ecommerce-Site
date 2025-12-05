namespace Ecommerce.PL.ViewModels.Products
{
    public class ProductApprovalViewModel
    {
        public string Role { get; set; }          // Admin / Leader / CoLeader / Uploader
        public string Status { get; set; }        // Pending / Approved / Rejected
        public string UserName { get; set; }      // Who approved it
        public DateTime ApprovedAt { get; set; }  // When it was approved/rejected
    }

}
