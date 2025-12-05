using AutoMapper;
using Ecommerce.DAL.Entities;
using Ecommerce.PL.ViewModels.Products;

namespace Ecommerce.PL.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // ProductApproval → ProductApprovalViewModel
            CreateMap<ProductApproval, ProductApprovalViewModel>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.AppUser.FullName));

            // Product → ProductViewModel
            CreateMap<Product, ProductViewModel>()
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
                .ReverseMap();

            // ProductCreateViewModel → Product
            CreateMap<ProductCreateViewModel, Product>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()) // ignore image, handled manually
                .ReverseMap();

            // ProductEditViewModel → Product
            CreateMap<ProductEditViewModel, Product>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()); // image handled manually

            // Product → ProductEditViewModel
            CreateMap<Product, ProductEditViewModel>()
                .ForMember(dest => dest.CurrentImageName, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(dest => dest.BrandList, opt => opt.Ignore()) // populated manually
                .ForMember(dest => dest.CategoryList, opt => opt.Ignore()); // populated manually
        }
    }
}
