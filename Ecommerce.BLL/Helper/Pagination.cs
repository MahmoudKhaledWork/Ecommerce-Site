namespace Ecommerce.BLL.Helper
{
    public class Pagination<T>
    {
        public IReadOnlyList<T> Items { get; set; }
        public int ItemsCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int PagesCount => (int)Math.Ceiling((double)ItemsCount / PageSize);
    }
}
