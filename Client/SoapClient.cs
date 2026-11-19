using System.Text;
using Soap_pasda.Soap;

namespace Soap_pasda.Client;

public class SoapClient : ISoapClient
{
    private readonly HttpClient _httpClient;

    public SoapClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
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