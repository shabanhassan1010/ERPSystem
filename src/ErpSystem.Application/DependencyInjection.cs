using Microsoft.Extensions.DependencyInjection;

namespace ErpSystem.Application;

public static class DependencyInjection
{
    // Each layer registers its own services, so Program.cs stays short.
    // Empty for now: every later step adds its lines here.
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
