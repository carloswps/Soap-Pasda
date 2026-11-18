using Microsoft.Extensions.Options;
using Soap_pasda.Client;
using Soap_pasda.Configurations;
using Soap_pasda.Service;

namespace Soap_pasda.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSoapIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SoapSettings>(configuration.GetSection("SoapSettings"));
        services.AddTransient<FeriadoService>();

        services.AddHttpClient<SoapClient>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<SoapSettings>>().Value;

            client.BaseAddress = new Uri(settings.SoapEndpoint);
        });

        return services;
    }
}