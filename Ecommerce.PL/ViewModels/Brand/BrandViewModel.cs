using Ecommerce.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.PL.ViewModels.Brand
{
    public class BrandViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Brand name is required")]
        [StringLength(100, ErrorMessage = "Brand name cannot exceed 100 characters")]
        public string Name { get; set; }
        //public string AppUserName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public IFormFile Image { get; set; }
        public string CurrentImageName { get; set; }
        public IReadOnlyList<Product> Products { get; set; } = new List<Product>();
        public int CountOfProduct { get; set; }
    }
}
