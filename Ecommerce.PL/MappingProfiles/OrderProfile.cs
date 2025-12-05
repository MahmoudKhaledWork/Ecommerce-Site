using AutoMapper;
using Ecommerce.DAL.Entities;
using Ecommerce.PL.ViewModels.Order;
namespace Ecommerce.PL.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderItem, OrderItemViewModel>().ReverseMap();
        }
    }
}
