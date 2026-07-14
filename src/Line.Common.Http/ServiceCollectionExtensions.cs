using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Line.Common.Http;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLineFastApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FastApiOptions>(configuration.GetSection(FastApiOptions.SectionName));
        services.AddHttpClient("fast-api", (sp, client) =>
        {
            var options = configuration.GetSection(FastApiOptions.SectionName).Get<FastApiOptions>()
                ?? new FastApiOptions();
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            if (!string.IsNullOrWhiteSpace(options.DeviceToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.DeviceToken);
            }
        });
        return services;
    }
}
