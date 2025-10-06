using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace StudentTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<IStudentRepository>(sp =>
                new StudentRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IStudentService, StudentService>();

            var app = builder.Build();

            
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // ?? Set default route to Student/Login
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Register}/{id?}");

            app.Run();
        }
    }
}
