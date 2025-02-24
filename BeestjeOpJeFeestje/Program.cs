using Microsoft.EntityFrameworkCore;
using Database_Layer;
using Microsoft.AspNetCore.Identity;
using Database_Layer.Models;
using Database_Layer.Seeding;
using Business_Layer;


namespace BeestjeOpJeFeestje
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Laad ConnectionString uit appsettings.json
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Services.AddDbContext<BeestjeOpJeFeestjeContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));

            // Identity Services toevoegen
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
                options => {
                    options.SignIn.RequireConfirmedAccount = false;
                    //Other options go here
                    }
                ).AddEntityFrameworkStores<BeestjeOpJeFeestjeContext>();

            // Versoepeling van wachtwoordseisen
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
            });


            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<BookingValidationService>();
            builder.Services.AddScoped<DiscountService>();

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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
