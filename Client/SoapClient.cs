using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;
using Soap_pasda.Configurations;

namespace Soap_pasda.Client;

public class SoapClient
{
    private readonly HttpClient _httpClient;

    public SoapClient(HttpClient httpClient, IOptions<SoapSettings> options)
    {
        _httpClient = httpClient;

        var settings = options.Value;

        var credentials = $"{settings.Username}:{settings.Password}";

        var encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Basic", encodedCredentials);
    }

    public async Task<string> SendAsync(string soapEnvelope, CancellationToken cancellationToken = default)
    {
        using var content = new StringContent(
            soapEnvelope,
            Encoding.UTF8,
            "text/xml");

        using var response = await _httpClient.PostAsync(
            string.Empty, content, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}