using Microsoft.EntityFrameworkCore;
using Database_Layer;
using Microsoft.AspNetCore.Identity;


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
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(
                options => {
                    options.SignIn.RequireConfirmedAccount = false;
                    //Other options go here
                    }
                ).AddEntityFrameworkStores<BeestjeOpJeFeestjeContext>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
