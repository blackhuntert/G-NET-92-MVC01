using BookStore.CustomMiddlewares;

namespace BookStore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRequestTiming();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"[Use] before next -> {context.Request.Path}");
                await next();
                Console.WriteLine($"[Use] after next  <- {context.Response.StatusCode}");
            });


            app.Map("/ping", branch =>
            {
                branch.Run(async context =>
                {
                    await context.Response.WriteAsync("pong");
                });
            });

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}