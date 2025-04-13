namespace BlazorHybrid.Application;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
        //services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachedRequestBehaviour<,>));
        return services;
    }

}