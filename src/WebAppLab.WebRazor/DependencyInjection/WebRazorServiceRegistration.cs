
using WebAppLab.WebRazor.Helpers;
using WebAppLab.WebRazor.Services;

namespace WebAppLab.WebRazor.DependencyInjection;

public static class WebRazorServiceRegistration
{
    public static IServiceCollection RegisterWebRazorServices(this IServiceCollection services, IConfiguration configuration)
    {
        /*
        services.AddControllersWithViews();

        services.AddHttpContextAccessor(); //(3) HttpContextAccessor for accessing the current HTTP context
        services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
            .AddNegotiate();
        services.AddAuthorization(options => 
        {
            options.FallbackPolicy = options.DefaultPolicy;
        });


        services.AddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();
        */

        services.AddRazorPages();
        services.AddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();

        services.Configure<RouteOptions>(options =>
        {
            options.LowercaseUrls = true;
            options.LowercaseQueryStrings = true;
            options.AppendTrailingSlash = true;
            // custom route constraints
            //options.ConstraintMap.Add("even", typeof(EvenRouteConstraint));
        });

        return services;
    }

}
