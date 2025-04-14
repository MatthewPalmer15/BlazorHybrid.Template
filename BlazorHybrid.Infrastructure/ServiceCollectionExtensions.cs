using BlazorHybrid.Infrastructure.Encryption;

namespace BlazorHybrid.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));


        services.AddScoped<IEncryptionService, EncryptionService>();

        return services;
    }
}