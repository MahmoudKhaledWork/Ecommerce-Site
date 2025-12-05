using AutoMapper;
using Ecommerce.DAL.Entities;
using Ecommerce.PL.ViewModels.Brand;

namespace Ecommerce.PL.MappingProfiles
{
    public class BrandProfile : Profile
    {
        public BrandProfile()
        {
            // Create → Brand
            CreateMap<BrandCreateViewModel, Brand>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()); // handled manually

            // Brand → Edit
            CreateMap<Brand, BrandEditViewModel>()
                .ForMember(dest => dest.CurrentImageUrl, opt => opt.MapFrom(src => src.ImageUrl));

            // Edit → Brand
            CreateMap<BrandEditViewModel, Brand>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()); // handled manually

            // Brand → ViewModel
            CreateMap<Brand, BrandViewModel>()
                .ForMember(dest => dest.CountOfProduct, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore());
        }
    }
}
