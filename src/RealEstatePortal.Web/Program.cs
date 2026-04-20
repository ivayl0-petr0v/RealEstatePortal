namespace RealEstatePortal.Web;

using Data;
using Data.Models;
using Data.Repository;
using Data.Repository.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Services.Core;
using RealEstatePortal.Services.Core.Contracts;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        string connectionString = builder.Configuration
            .GetConnectionString("SqlServerDev") ?? throw new InvalidOperationException("Connection string 'SqlServerDev' not found.");

        builder.Services.AddDbContext<RealEstateDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        //Register repositories
        builder.Services.AddScoped<IAgentRepository, AgentRepository>();
        builder.Services.AddScoped<IBaseRepository, BaseRepository>();

        //Register services
        builder.Services.AddScoped<IAgentService, AgentService>();
        builder.Services.AddScoped<IRealEstateService, RealEstateService>();
        builder.Services.AddScoped<ICategoryService, CategoryService>();
        builder.Services.AddScoped<ICityService, CityService>();
        builder.Services.AddScoped<IFeatureService, FeatureService>();

        builder.Services
            .AddDefaultIdentity<ApplicationUser>(options =>
            {
                ConfigureIdentity(builder.Configuration, options);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<RealEstateDbContext>();

        builder.Services.AddControllersWithViews();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
        );
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
        app.MapRazorPages();

        app.Run();
    }
    private static void ConfigureIdentity(ConfigurationManager configuration, IdentityOptions options)
    {
        options.SignIn.RequireConfirmedAccount = configuration
            .GetValue<bool>("Identity:SignIn:RequireConfirmedAccount");
        options.SignIn.RequireConfirmedEmail = configuration
            .GetValue<bool>("Identity:SignIn:RequireConfirmedEmail");
        options.SignIn.RequireConfirmedPhoneNumber = configuration
            .GetValue<bool>("Identity:SignIn:RequireConfirmedPhoneNumber");

        options.Password.RequireDigit = configuration
            .GetValue<bool>("Identity:Password:RequireDigit");
        options.Password.RequiredLength = configuration
            .GetValue<int>("Identity:Password:RequiredLength");
        options.Password.RequiredUniqueChars = configuration
            .GetValue<int>("Identity:Password:RequiredUniqueChars");
        options.Password.RequireNonAlphanumeric = configuration
            .GetValue<bool>("Identity:Password:RequireNonAlphanumeric");
        options.Password.RequireUppercase = configuration
            .GetValue<bool>("Identity:Password:RequireUppercase");
        options.Password.RequireLowercase = configuration
            .GetValue<bool>("Identity:Password:RequireLowercase");
    }
}
