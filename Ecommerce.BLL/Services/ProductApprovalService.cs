using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Context;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Specification.ProductApprovalSpec;

public class ProductApprovalService : IProductApprovalService
{
    private readonly EcommerceDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public ProductApprovalService(EcommerceDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    // -----------------------
    // GET APPROVALS FOR PRODUCT
    // -----------------------
    public async Task<IReadOnlyList<ProductApproval>> GetApprovalsForProductAsync(int productId)
    {
        var spec = new ApprovalsForProductSpec(productId);
        return await _unitOfWork.Repository<ProductApproval>()
                                .GetAllWithSpecAsync(spec);
    }

    // -----------------------
    // APPROVE
    // -----------------------
    public async Task<bool> ApproveAsync(int productId, string role, int userId)
    {
        var spec = new ExistingApprovalSpec(productId, role);

        var existingApproval = await _unitOfWork.Repository<ProductApproval>()
                                                .GetEntityWithSpecAsync(spec);

        if (existingApproval != null)
        {
            existingApproval.StatusId = 2;
            existingApproval.ApprovedAt = DateTime.Now;
        }
        else
        {
            await _unitOfWork.Repository<ProductApproval>().AddAsync(new ProductApproval
            {
                ProductId = productId,
                Role = role,
                StatusId = 2,
                AppUserId = userId,
                ApprovedAt = DateTime.Now
            });
        }

        return await _unitOfWork.CompleteAsync() > 0;
    }

    // -----------------------
    // REJECT
    // -----------------------
    public async Task<bool> RejectAsync(int productId, string role, int userId)
    {
        var spec = new ExistingApprovalSpec(productId, role);

        var existingApproval = await _unitOfWork.Repository<ProductApproval>()
                                                .GetEntityWithSpecAsync(spec);

        if (existingApproval != null)
        {
            existingApproval.StatusId = 3;
            existingApproval.ApprovedAt = DateTime.Now;
        }
        else
        {
            await _unitOfWork.Repository<ProductApproval>().AddAsync(new ProductApproval
            {
                ProductId = productId,
                Role = role,
                StatusId = 3,
                AppUserId = userId,
                ApprovedAt = DateTime.Now
            });
        }

        return await _unitOfWork.CompleteAsync() > 0;
    }

    // -----------------------
    // FULLY APPROVED CHECK
    // -----------------------
    public async Task<bool> IsFullyApprovedAsync(int productId)
    {
        var spec = new FullyApprovedSpec(productId);

        var product = await _unitOfWork.Repository<Product>()
                                       .GetEntityWithSpecAsync(spec);

        return product != null;
    }

    // -----------------------
    // REJECTED CHECK
    // -----------------------
    public async Task<bool> IsRejectedAsync(int productId)
    {
        var spec = new RejectedSpec(productId);

        var product = await _unitOfWork.Repository<Product>()
                                       .GetEntityWithSpecAsync(spec);

        return product != null;
    }
}
