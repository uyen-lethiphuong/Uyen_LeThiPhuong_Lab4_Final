using Microsoft.EntityFrameworkCore;
using Uyen_LeThiPhuong_Lab4.Data;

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

            // 2. Build ứng dụng (MỐC RANH GIỚI)
            var app = builder.Build();

            // --- KHÔNG ĐƯỢC VIẾT builder.Services Ở DƯỚI DÒNG NÀY ---

            // 3. Cấu hình HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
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
