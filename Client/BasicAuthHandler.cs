using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;
using Soap_pasda.Configurations;

namespace Soap_pasda.Client;

public class BasicAuthHandler : DelegatingHandler
{
    private readonly SoapSettings _settings;

    public BasicAuthHandler(IOptions<SoapSettings> options)
    {
        _settings = options.Value;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var credentials = $"{_settings.Username}:{_settings.Password}";

        var encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);

        return base.SendAsync(request, cancellationToken);
    }
}