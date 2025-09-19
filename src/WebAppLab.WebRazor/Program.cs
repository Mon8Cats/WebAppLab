using Serilog;
using WebAppLab.Application.DependencyInjection;
using WebAppLab.Infrastructure.DependencyInjection;
using WebAppLab.WebRazor.DependencyInjection;


namespace WebAppLab.WebRazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //builder.Services.AddRazorPages();

            builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));

            builder.Services.RegisterApplicationServices(builder.Configuration);
            builder.Services.RegisterInfrastructureServices(builder.Configuration);
            builder.Services.RegisterWebRazorServices(builder.Configuration);


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSerilogRequestLogging();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
