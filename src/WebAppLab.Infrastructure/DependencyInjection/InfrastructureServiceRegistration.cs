using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Infrastructure.Data;
using WebAppLab.Infrastructure.Data.Repositories;

namespace WebAppLab.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        /*
        services.AddDbContext<StricProductionDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("StricProductionConnection")
            , sqlServerOptions => sqlServerOptions.CommandTimeout(300)));

        services.AddDbContext<StricLegacyDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("StricLegacyConnection")
            , sqlServerOptions => sqlServerOptions.CommandTimeout(300)));

        services.AddScoped<IUserFeedbackRepository, UserFeedbackRepository>();
        */
        services.AddDbContext<SqliteDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("SqliteConnection")
            , sqliteOptions => sqliteOptions.CommandTimeout(300)));

        services.AddScoped<IEmployeeRepository, MockEmployeeRepository>();

        return services;
    }

}
