using Microsoft.EntityFrameworkCore;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.DAL.Database;
using ThreeTier.DAL.Repo.Abstraction;
using ThreeTier.DAL.Repo.Implementation;
using ThreeTier.BLL.Mapper;
using AutoMapper;
using ThreeTier.BLL.Service.Implementation;
using Microsoft.AspNetCore.Mvc.Razor;
using ThreeTier.PL.Language;
using Microsoft.AspNetCore.Localization;



namespace ThreeTier.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            builder.Services.AddDbContext<AppDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddControllersWithViews()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization(
                options =>
                {
                    options.DataAnnotationLocalizerProvider = (type, factory) =>
                         factory.Create(typeof(SharedResource));
                });


            //Depenency Injection 


            //.Services.AddInDAL();

            builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            builder.Services.AddScoped<IEmployeeService,EmployeeService>();

            builder.Services.AddScoped<IDepartmentRepo,DepartmentRepo>();
            builder.Services.AddScoped<IDepartmentService,DepartmentService>();

            builder.Services.AddAutoMapper(m => m.AddProfile(new DomianProfile()));
            builder.Services.AddAutoMapper(m => m.AddProfile(new DepartmentMapping()));

            var app = builder.Build();
            var SupportedCultures = new[] { "en-US", "ar-EG" };

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-US"),
                //SupportedCultures = SupportedCultures,
                //SupportedUICultures = SupportedCultures
            };

            app.UseRequestLocalization(localizationOptions);
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
