using Ecommerce.DAL.Entities;

namespace Ecommerce.BLL.Interfaces
{
    public interface IProductApprovalService
    {
        Task<IReadOnlyList<ProductApproval>> GetApprovalsForProductAsync(int productId);
        Task<bool> ApproveAsync(int productId, string role, int userId);
        Task<bool> RejectAsync(int productId, string role, int userId);
        Task<bool> IsFullyApprovedAsync(int productId);
        Task<bool> IsRejectedAsync(int productId);
    }
}
