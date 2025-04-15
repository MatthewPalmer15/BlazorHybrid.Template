using BlazorHybrid.Infrastructure.Encryption;
using BlazorHybrid.Infrastructure.Services.Caching;
using BlazorHybrid.Infrastructure.Services.Csv;
using BlazorHybrid.Infrastructure.Services.Notification;

#if ANDROID
using BlazorHybrid.Infrastructure.Platforms.Android;
#endif


#if WINDOWS
using BlazorHybrid.Infrastructure.Platforms.Windows;
#endif


#if IOS
using BlazorHybrid.Infrastructure.Platforms.iOS;
#endif

namespace BlazorHybrid.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));

        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<ICsvService, CsvService>();

        services.AddMemoryCache();
        services.AddScoped<ICacheManager, CacheManager>();



#if ANDROID
        services.AddScoped<INotificationManager, NotificationService>();
#endif
#if WINDOWS
        services.AddScoped<INotificationManager, NotificationService>();
#endif
#if IOS
        services.AddScoped<INotificationManager, NotificationService>();
#endif

        return services;
    }
}