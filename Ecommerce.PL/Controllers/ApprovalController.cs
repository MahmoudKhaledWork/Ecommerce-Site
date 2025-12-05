using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.PL.Controllers
{
    [Authorize]
    public class ApprovalController : Controller
    {
        private readonly IProductApprovalService _approvalService;
        private readonly UserManager<AppUser> _userManager;

        public ApprovalController(
            IProductApprovalService approvalService,
            UserManager<AppUser> userManager)
        {
            _approvalService = approvalService;
            _userManager = userManager;
        }

        // ------------------------------------------------------
        // SHOW APPROVAL DETAILS FOR A PRODUCT
        // ------------------------------------------------------
        public async Task<IActionResult> Details(int productId)
        {
            var approvals = await _approvalService.GetApprovalsForProductAsync(productId);

            ViewBag.ProductId = productId;

            return View(approvals);
        }

        // ------------------------------------------------------
        // APPROVE
        // ------------------------------------------------------
        [Authorize(Roles = "Leader,CoLeader,Admin")]
        public async Task<IActionResult> Approve(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            string role = roles.First(); // CurrentUser Role

            await _approvalService.ApproveAsync(productId, role, user.Id);

            // Check if the product is now fully approved
            bool fullyApproved = await _approvalService.IsFullyApprovedAsync(productId);

            TempData["Success"] = fullyApproved
                ? "Product fully approved!"
                : "Approval saved! Waiting for remaining approvals.";

            return RedirectToAction("Index", "Product");
        }

        // ------------------------------------------------------
        // REJECT
        // ------------------------------------------------------
        [Authorize(Roles = "Leader,CoLeader,Admin")]
        public async Task<IActionResult> Reject(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            string role = roles.First();

            await _approvalService.RejectAsync(productId, role, user.Id);

            TempData["Error"] = "Product was rejected.";

            return RedirectToAction("Details", new { productId });
        }

        // ------------------------------------------------------
        // OVERALL STATUS
        // ------------------------------------------------------
        public async Task<IActionResult> Status(int productId)
        {
            if (await _approvalService.IsRejectedAsync(productId))
            {
                return Json(new { status = "Rejected" });
            }

            if (await _approvalService.IsFullyApprovedAsync(productId))
            {
                return Json(new { status = "Fully Approved" });
            }

            return Json(new { status = "Pending / Partially Approved" });
        }
    }
}
