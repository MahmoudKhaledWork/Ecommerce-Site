using System.ComponentModel.DataAnnotations;

public class BrandEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    public string? Description { get; set; }

    [Display(Name = "Brand Image")]
    public IFormFile? Image { get; set; }

    public string? CurrentImageUrl { get; set; }
}
