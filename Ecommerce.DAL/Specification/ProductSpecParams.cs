namespace Ecommerce.DAL.Specification
{
    public class ProductSpecParams
    {
        // Filtering
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }

        // Sorting
        public string? OrderBy { get; set; } = "name";      // e.g., "price", "brand", "name"
        public string? SortOrder { get; set; }     // "asc" or "desc"

        // Pagination
        public int PageIndex { get; set; } = 1;
        private int pageSize = 9;
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > 9 ? 9 : value;
        }

        // Search
        private string? search;
        public string? Search
        {
            get => search;
            set => search = value?.Trim().ToLower();
        }
    }
}
