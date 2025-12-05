using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DAL.Context
{
    public class EcommerceDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductApproval> ProductApprovals { get; set; }
        public DbSet<ApprovalStatus> ApprovalStatuses { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>()
            .HasOne(p => p.AppUser)
            .WithMany(p => p.Products)
            .HasForeignKey(p => p.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Product>()
            .HasOne(p => p.Brand)
            .WithMany(p => p.Products)
            .HasForeignKey(p => p.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(p => p.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductApproval>()
            .HasOne(pa => pa.Product)
            .WithMany(p => p.Approvals)
            .HasForeignKey(pa => pa.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductApproval>()
                .HasOne(pa => pa.AppUser)
                .WithMany()
                .HasForeignKey(pa => pa.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductApproval>()
                .HasOne(pa => pa.Status)
                .WithMany()
                .HasForeignKey(pa => pa.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order -> AppUser (Customer)
            builder.Entity<Order>()
                .HasOne(o => o.AppUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItem -> Order
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderItem -> Product
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
