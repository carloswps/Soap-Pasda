using System.Net;
using System.Text;
using System.Xml.Linq;

namespace Soap_pasda.Client;

public class SoapClient : ISoapClient
{
    private readonly HttpClient _httpClient;

    public SoapClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> SendAsync(string soapEnvelope, CancellationToken cancellationToken = default, string? soapAction = null)
    {
        using var content = new StringContent(
            soapEnvelope,
            Encoding.UTF8,
            "text/xml");

        using var request = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            Content = content
        };

        if (soapAction is not null)
        {
            request.Headers.TryAddWithoutValidation("SOAPACTION", $"\"{soapAction}\"");
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        ThrowIfFault(body, response.StatusCode);
        response.EnsureSuccessStatusCode();

        return body;
    }

    private static void ThrowIfFault(string body, HttpStatusCode statusCode)
    {
        if (string.IsNullOrWhiteSpace(body)) return;

        XDocument doc;

        try { doc = XDocument.Parse(body); } catch { return; }

        var fault = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultcode")?.Value;

        if (fault is null) return;

        var msg = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultstring")?.Value;

        throw new SoapFaultException(fault, msg ?? $"SOAP Fault with status code {statusCode}");
    }
}