using AutoMapper;
using Ecommerce.BLL.Helper;
using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Specification;
using Ecommerce.PL.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommerce.PL.Controllers
{
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductServices _productService;
        private readonly IProductApprovalService _approvalService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public ProductController(
            IUnitOfWork unitOfWork,
            IProductServices productService,
            IProductApprovalService approvalService,
            IMapper mapper,
            UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _productService = productService;
            _approvalService = approvalService;
            _mapper = mapper;
            _userManager = userManager;
        }

        #region INDEX
        public async Task<IActionResult> Index([FromQuery] ProductSpecParams param)
        {
            var filteredProducts = await _productService.GetFilteredProductsAsync(param);
            var mappedItems = _mapper.Map<IReadOnlyList<ProductViewModel>>(filteredProducts.Items);
            foreach (var productVm in mappedItems)
            {
                var approvals = await _approvalService.GetApprovalsForProductAsync(productVm.Id);

                // Map list of approvals
                productVm.Approvals = approvals.Select(a => new ProductApprovalViewModel
                {
                    Role = a.Role,
                    Status = a.Status.Name,
                    UserName = a.AppUser.FullName,
                    ApprovedAt = a.ApprovedAt
                }).ToList();

                // Computed properties for each role
                productVm.AdminApproved = approvals.Any(a => a.Role == "Admin" && a.StatusId == 2);
                productVm.LeaderApproved = approvals.Any(a => a.Role == "Leader" && a.StatusId == 2);
                productVm.CoLeaderApproved = approvals.Any(a => a.Role == "CoLeader" && a.StatusId == 2);
            }
            var vm = new PaginatedListViewModel<ProductViewModel>
            {
                Items = mappedItems,
                PageIndex = filteredProducts.PageIndex,
                PageSize = filteredProducts.PageSize,
                TotalCount = filteredProducts.ItemsCount,
                Search = param.Search,
                OrderBy = param.OrderBy,
                SortOrder = param.SortOrder,
                BrandId = param.BrandId,
                Brands = await GetBrandList(param.BrandId),

                CategoryId = param.CategoryId,
                Categories = await GetCategoryList(param.CategoryId),

                CanManage = CanManage()
            };
            return View(vm);
        }
        #endregion

        #region CREATE
        [Authorize(Roles = "Uploader")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ProductCreateViewModel
            {
                BrandList = await GetBrandList(),
                CategoryList = await GetCategoryList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uploader")]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BrandList = await GetBrandList();
                model.CategoryList = await GetCategoryList();
                return View(model);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            string imageFileName = null;

            if (model.Image != null)
                imageFileName = await DocumentSettings.UploadFileAsync(model.Image, "Products");

            var product = _mapper.Map<Product>(model);
            product.ImageUrl = imageFileName;
            product.AppUserId = currentUser.Id;

            await _unitOfWork.Repository<Product>().AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return NotFound();

            await GetBrandList();
            await GetCategoryList();

            var viewModel = _mapper.Map<ProductViewModel>(product);
            return View(viewModel);
        }
        #endregion

        #region EDIT
        [Authorize(Roles = "Uploader,Admin,Leader,CoLeader")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return NotFound();

            var model = _mapper.Map<ProductEditViewModel>(product);
            model.BrandList = await GetBrandList(model.BrandId);
            model.CategoryList = await GetCategoryList(model.CategoryId);

            var approvals = await _approvalService.GetApprovalsForProductAsync(id);
            model.Approvals = approvals.Select(a => new ProductApprovalViewModel
            {
                Role = a.Role,
                Status = a.Status.Name,
                UserName = a.AppUser.FullName,
                ApprovedAt = a.ApprovedAt
            }).ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uploader,Admin,Leader,CoLeader")]
        public async Task<IActionResult> Edit(int id, ProductEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BrandList = await GetBrandList(model.BrandId);
                model.CategoryList = await GetCategoryList(model.CategoryId);
                return View(model);
            }

            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return NotFound();

            if (model.Image != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                    DocumentSettings.DeleteFile(product.ImageUrl, "Products");

                product.ImageUrl = await DocumentSettings.UploadFileAsync(model.Image, "Products");
            }

            _mapper.Map(model, product);
            _unitOfWork.Repository<Product>().Update(product);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region DELETE
        [Authorize(Roles = "Uploader,Admin,Leader,CoLeader")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return NotFound();
            await GetBrandList();
            await GetCategoryList();
            var viewModel = _mapper.Map<ProductViewModel>(product);
            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uploader,Admin,Leader,CoLeader")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return NotFound();

            if (!string.IsNullOrEmpty(product.ImageUrl))
                DocumentSettings.DeleteFile(product.ImageUrl, "Products");

            _unitOfWork.Repository<Product>().Delete(product);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region MY PRODUCTS
        [HttpGet]
        public async Task<IActionResult> MyProducts()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var myProducts = await _productService.GetMyProducts(currentUser.Id);
            var mappedProducts = _mapper.Map<IReadOnlyList<ProductViewModel>>(myProducts);

            foreach (var productVm in mappedProducts)
            {
                var approvals = await _approvalService.GetApprovalsForProductAsync(productVm.Id);
                productVm.Approvals = approvals.Select(a => new ProductApprovalViewModel
                {
                    Role = a.Role,
                    Status = a.Status.Name,
                    UserName = a.AppUser.FullName,
                    ApprovedAt = a.ApprovedAt
                }).ToList();

                productVm.AdminApproved = approvals.Any(a => a.Role == "Admin" && a.StatusId == 2);
                productVm.LeaderApproved = approvals.Any(a => a.Role == "Leader" && a.StatusId == 2);
                productVm.CoLeaderApproved = approvals.Any(a => a.Role == "CoLeader" && a.StatusId == 2);
            }

            return View(mappedProducts);
        }
        #endregion

        #region HELPERS
        private async Task<IEnumerable<SelectListItem>> GetBrandList(int? selectedId = null)
        {
            var brands = await _unitOfWork.Repository<Brand>().GetAllAsync();
            return brands.Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Name,
                Selected = selectedId.HasValue && b.Id == selectedId.Value
            });
        }

        private async Task<IEnumerable<SelectListItem>> GetCategoryList(int? selectedId = null)
        {
            var categories = await _unitOfWork.Repository<Category>().GetAllAsync();
            return categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = selectedId.HasValue && c.Id == selectedId.Value
            });
        }

        private bool CanManage()
        {
            return User.IsInRole("Admin") ||
                   User.IsInRole("CoLeader") ||
                   User.IsInRole("Leader") ||
                   User.IsInRole("Uploader");
        }

        //private async Task<ProductIndexViewModel> BuildProductIndexViewModelAsync(
        //    ProductSpecParams param,
        //    IReadOnlyList<ProductViewModel> mappedItems,
        //    Pagination<Product> filteredProducts)
        //{
        //    return new ProductIndexViewModel
        //    {
        //        BrandId = param.BrandId,
        //        Brands = await GetBrandList(),
        //        CategoryId = param.CategoryId,
        //        Categories = await GetCategoryList(),
        //        Search = param.Search,
        //        OrderBy = param.OrderBy,
        //        Descending = param.IsDescending,

        //        CanManage = CanManage(),
        //        Products = new Pagination<ProductViewModel>
        //        {
        //            Items = mappedItems,
        //            PageSize = filteredProducts.PageSize,
        //            PageIndex = filteredProducts.PageIndex,
        //            ItemsCount = filteredProducts.ItemsCount
        //        }
        //    };
        //}
        #endregion
    }
}
