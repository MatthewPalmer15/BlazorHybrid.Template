using Microsoft.EntityFrameworkCore;

namespace BlazorHybrid.Database;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "app.db")}"));
        services.AddScoped<IDbContext, ApplicationDbContext>();
        return services;
    }
}