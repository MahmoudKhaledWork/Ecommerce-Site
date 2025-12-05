using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommerce.PL.ViewModels.Order
{
    public class OrderCreateViewModel
    {
        public List<OrderItemViewModel> SelectedItems { get; set; } = new();
        public List<SelectListItem> Products { get; set; }

        // Customer Info
        [ValidateNever, BindNever]
        public string CustomerName { get; set; } = string.Empty;
        [ValidateNever, BindNever]
        public string CustomerEmail { get; set; } = string.Empty;

        public decimal TotalPrice =>
            SelectedItems.Sum(i => i.UnitPrice * i.Quantity);
    }

}
