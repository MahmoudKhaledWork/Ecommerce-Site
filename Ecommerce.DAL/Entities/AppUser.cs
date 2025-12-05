using Microsoft.AspNetCore.Identity;

namespace Ecommerce.DAL.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; }
        public ICollection<Product> Products { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
