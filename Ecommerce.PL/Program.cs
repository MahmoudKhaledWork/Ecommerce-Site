using Ecommerce.BLL.Interfaces;
using Ecommerce.BLL.Services;
using Ecommerce.DAL.Context;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;
using Ecommerce.DAL.Repositories;
using Ecommerce.PL.MappingProfiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add Db
            builder.Services.AddDbContext<EcommerceDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Add Identity 
            builder.Services.AddIdentity<AppUser, AppRole>(options =>
            {

                options.Password.RequiredUniqueChars = 1;
                options.Password.RequiredLength = 3;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddEntityFrameworkStores<EcommerceDbContext>()
            .AddDefaultTokenProviders();

            // HTTP Context Accessor
            builder.Services.AddHttpContextAccessor();

            // Add DI
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IProductServices, ProductServices>();
            builder.Services.AddScoped<IBrandServices, BrandServices>();
            builder.Services.AddScoped<IProductApprovalService, ProductApprovalService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddAutoMapper(options =>
            {
                options.AddProfile<ProductProfile>();
                options.AddProfile<BrandProfile>();
                options.AddProfile<OrderProfile>();
            });


            builder.Services.AddSession();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                // Resolve required services
                var context = services.GetRequiredService<EcommerceDbContext>();


                // Seed users and roles
                await EcommerceContextSeed.SeedUserAsync(services);

                // Seed categories (lookup data)
                await EcommerceContextSeed.SeedCategoryAsync(context);

                //await EcommerceContextSeed.SeedApprovalStatusAsync(context);  

            }


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
