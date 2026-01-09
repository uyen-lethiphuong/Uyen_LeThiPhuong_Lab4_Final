using Microsoft.EntityFrameworkCore;
using Uyen_LeThiPhuong_Lab4.Data;
using Microsoft.OpenApi; // Correct using directive for OpenApiInfo and SwaggerGen
using Microsoft.Extensions.DependencyInjection;

namespace Uyen_LeThiPhuong_Lab4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Đăng ký dịch vụ (PHẢI Ở TRÊN var app = builder.Build())
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddEndpointsApiExplorer(); // Correct method name
            builder.Services.AddSwaggerGen(c => {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
                // Dòng này giúp Swagger không bị bối rối nếu có các class trùng tên
                c.CustomSchemaIds(type => type.FullName);
            });

            // 2. Build ứng dụng (MỐC RANH GIỚI)
            var app = builder.Build();

            // --- KHÔNG ĐƯỢC VIẾT builder.Services Ở DƯỚI DÒNG NÀY ---

            // 3. Cấu hình HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.MapControllers();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapControllers();
            app.Run();
        }
    }
}
