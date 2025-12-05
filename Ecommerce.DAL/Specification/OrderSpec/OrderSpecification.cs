using Ecommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DAL.Specification.OrderSpec
{
    public class OrderSpecification : BaseSpecification<Order>
    {
        public OrderSpecification(int? AppUserId) : base(P => P.AppUserId == AppUserId)
        {
            AddInclude(P => P.AppUser);
            AddInclude(P => P.OrderItems);
            AddInclude(P => P.Include(O => O.OrderItems).ThenInclude(P => P.Product));
        }

        public OrderSpecification(int OrderId) : base(P => P.Id == OrderId)
        {
            AddInclude(P => P.AppUser);
            AddInclude(P => P.OrderItems);
            AddInclude(P => P.Include(O => O.OrderItems).ThenInclude(P => P.Product));

        }
        public OrderSpecification(int OrderId, int AppUserId) : base(P => P.AppUserId == AppUserId && P.Id == OrderId)
        {
            AddInclude(P => P.AppUser);
            AddInclude(P => P.OrderItems);
            AddInclude(P => P.Include(O => O.OrderItems).ThenInclude(P => P.Product));

        }
    }
}
