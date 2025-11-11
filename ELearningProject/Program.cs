using ELearningProject.Context;
using ELearningProject.middlewares;
using ELearningProject.Models;
using ELearningProject.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NLog.Web;

namespace ELearningProject
{
    public class Program
    {
    
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.UseNLog();
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<FacultyContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(op =>
            {
                op.Password.RequireLowercase = false;
                op.Password.RequireUppercase = false;
                op.Password.RequiredLength = 4;
                op.Password.RequireNonAlphanumeric = false;

            }).AddEntityFrameworkStores<FacultyContext>();

            //builder.Services.ConfigureApplicationCookie(options =>
            //{
            //    options.AccessDeniedPath = "/Account/Login";
            //});
            var app = builder.Build();
            
          //  app.UseMiddleware<LoggingMiddleware>();
           // app.UseMiddleware<ExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=account}/{action=register}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
