using Microsoft.Extensions.Options;
using Soap_pasda.Client;
using Soap_pasda.Configurations;
using Soap_pasda.Models;
using Soap_pasda.Parsers;
using Soap_pasda.Service;
using Soap_pasda.Soap;

namespace Soap_pasda.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSoapIntegration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SoapSettings>(configuration.GetSection("SoapSettings"));
        services.Configure<SoapResponseSettings>(
            configuration.GetSection("SoapResponseSettings"));

        services.AddTransient<BasicAuthHandler>();

        services.AddHttpClient<ISoapClient, SoapClient>((serviceProvider, client) =>
            {
                var settings = serviceProvider
                    .GetRequiredService<IOptions<SoapSettings>>()
                    .Value;

                client.BaseAddress = new Uri(settings.SoapEndpoint);
            })
            .AddHttpMessageHandler<BasicAuthHandler>();

        services.AddSingleton<ISoapEnvelopeBuilder, SoapEnvelopeBuilder>();
        services.AddTransient<ISoapPayloadExtractor, SoapResponseParser>();
        services.AddTransient<IXmlParser<Feriado>, FeriadoParser>();
        services.AddTransient<FeriadoEnvelopeBuilder>();
        services.AddTransient<FeriadoService>();

        services.AddSingleton(TimeProvider.System);

        services.AddTransient<RetiradaArquivoNomeBuilder>();
        services.AddTransient<RetiradaCondicionalEnvelopeBuilder>();
        services.AddTransient<RetiradaCondicionalParser>();
        services.AddTransient<RetiradaCondicionalService>();

        services.AddTransient<RetornoArquivoNomeBuilder>();
        services.AddTransient<RetornoEnvelopeBuilder>();
        services.AddTransient<RetornoParser>();
        services.AddTransient<RetornoService>();

        return services;
    }
}