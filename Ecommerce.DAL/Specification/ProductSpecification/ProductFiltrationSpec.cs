using Ecommerce.DAL.Entities;

namespace Ecommerce.DAL.Specification.ProductSpecification
{
    public class ProductFiltrationSpec : BaseSpecification<Product>
    {
        public ProductFiltrationSpec(ProductSpecParams param)
             : base(p =>
                 (string.IsNullOrEmpty(param.Search) || p.Name.ToLower().Contains(param.Search)) &&
                 (!param.BrandId.HasValue || p.BrandId == param.BrandId) &&
                 (!param.CategoryId.HasValue || p.CategoryId == param.CategoryId)
             )
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Category);

            // Sorting logic
            switch (param.OrderBy?.ToLower())
            {
                case "price":
                    if (param.SortOrder == "Desc")
                        AddOrderByDesc(p => p.Price);
                    else
                        AddOrderBy(p => p.Price);
                    break;

                case "brand":
                    if (param.SortOrder == "Desc")
                        AddOrderByDesc(p => p.Brand.Name);
                    else
                        AddOrderBy(p => p.Brand.Name);
                    break;

                default: // name
                    if (param.SortOrder == "Desc")
                        AddOrderByDesc(p => p.Name);
                    else
                        AddOrderBy(p => p.Name);
                    break;
            }

            // Pagination
            ApplyPagination((param.PageIndex - 1) * param.PageSize, param.PageSize);
        }
    }
}
