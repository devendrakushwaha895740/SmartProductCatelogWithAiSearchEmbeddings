using Microsoft.EntityFrameworkCore;
using SmartProductCatalog.Data;
using SmartProductCatalog.Repositories;
using SmartProductCatalog.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using SmartProductCatalog.Middleware;

namespace SmartProductCatalog;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();
        builder.Services.AddRazorPages();
        builder.Services.AddHttpClient();
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => options.LoginPath = "/Account/Login");
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<IEmbeddingService, GeminiEmbeddingService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            await DbInitializer.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
     name: "default",
     pattern: "{controller=Products}/{action=Index}/{id?}")
     .WithStaticAssets();
        app.MapRazorPages();

        app.Run();
    }
}
