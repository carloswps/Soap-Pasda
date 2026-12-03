namespace Soap_pasda.Client;

public interface ISoapClient
{
    Task<string> SendAsync(string soapEnvelope, CancellationToken cancellationToken = default, string? soapAction = null);
}