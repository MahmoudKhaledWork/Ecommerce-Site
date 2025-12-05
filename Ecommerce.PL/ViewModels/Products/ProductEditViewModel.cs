using Ecommerce.PL.ViewModels.Products;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class ProductEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name Is Required")]
    [StringLength(100, ErrorMessage = "Product Length Can't Exceed 100 Chars")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price Is Required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price Must Be Greater Than 0")]
    public decimal Price { get; set; }

    [Display(Name = "Product Image")]
    public IFormFile? Image { get; set; }

    [ValidateNever]
    public string? CurrentImageName { get; set; }  

    [Required(ErrorMessage = "Brand Is Required")]
    [Display(Name = "Brand")]
    public int BrandId { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> BrandList { get; set; } = Enumerable.Empty<SelectListItem>();

    [Required(ErrorMessage = "Category Is Required")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> CategoryList { get; set; } = Enumerable.Empty<SelectListItem>();

    public List<ProductApprovalViewModel> Approvals { get; set; } = new();

}
