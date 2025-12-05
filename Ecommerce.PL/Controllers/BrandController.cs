using AutoMapper;
using Ecommerce.BLL.Helper;
using Ecommerce.BLL.Interfaces;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.PL.ViewModels.Brand;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.PL.Controllers
{
    public class BrandController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBrandServices _brandService;

        public BrandController(IUnitOfWork unitOfWork, IMapper mapper, IBrandServices brandService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _brandService = brandService;
        }

        // =============================================================
        // INDEX
        // =============================================================
        public async Task<IActionResult> Index()
        {
            var brands = await _unitOfWork.Repository<Brand>().GetAllAsync();
            var brandViewModels = _mapper.Map<IReadOnlyList<BrandViewModel>>(brands);

            foreach (var brandVm in brandViewModels)
            {
                // Count how many products belong to this brand
                brandVm.CountOfProduct = await _brandService.GetBrandCountWithSpec(brandVm.Id);

                //  load products 
                brandVm.Products = await _brandService.GetProductBrandWithSpec(brandVm.Id);
            }

            return View(brandViewModels);
        }

        // =============================================================
        // CREATE
        // =============================================================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? imageFileName = null;
            if (model.Image != null)
            {
                imageFileName = await DocumentSettings.UploadFileAsync(model.Image, "Brands");
            }

            var brand = _mapper.Map<Brand>(model);
            brand.ImageUrl = imageFileName;

            await _unitOfWork.Repository<Brand>().AddAsync(brand);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }

        // =============================================================
        // EDIT
        // =============================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            var model = _mapper.Map<BrandEditViewModel>(brand);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BrandEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            // handle image update
            if (model.Image != null)
            {
                if (!string.IsNullOrEmpty(brand.ImageUrl))
                    DocumentSettings.DeleteFile(brand.ImageUrl, "Brands");

                brand.ImageUrl = await DocumentSettings.UploadFileAsync(model.Image, "Brands");
            }

            _mapper.Map(model, brand);
            _unitOfWork.Repository<Brand>().Update(brand);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }

        // =============================================================
        // DELETE
        // =============================================================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            var vm = _mapper.Map<BrandViewModel>(brand);
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            if (!string.IsNullOrEmpty(brand.ImageUrl))
                DocumentSettings.DeleteFile(brand.ImageUrl, "Brands");

            _unitOfWork.Repository<Brand>().Delete(brand);
            await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }

        // =============================================================
        // DETAILS
        // =============================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            var vm = _mapper.Map<BrandViewModel>(brand);
            vm.Products = await _brandService.GetProductBrandWithSpec(id);
            vm.CountOfProduct = vm.Products.Count;

            return View(vm);
        }
    }
}
