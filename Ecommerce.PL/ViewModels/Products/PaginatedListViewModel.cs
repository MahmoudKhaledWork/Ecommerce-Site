using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommerce.PL.ViewModels.Products
{
    public class PaginatedListViewModel<TItem>
    {
        // The items on the current page
        public IReadOnlyList<TItem> Items { get; set; } = new List<TItem>();

        // Pagination
        public int PageIndex { get; set; }
        public int PageSize { get; set; } = 9;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        // Sorting
        public string? OrderBy { get; set; } = "name";
        public string SortOrder { get; set; }

        // Search
        public string? Search { get; set; }

        // Filters (generic, can be used for Brand, Category, etc.)
        public int? BrandId { get; set; }
        public IEnumerable<SelectListItem> Brands { get; set; } = Enumerable.Empty<SelectListItem>();

        public int? CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

        // Optional: for management features
        public bool CanManage { get; set; } = false;
    }
}
