using System.Xml.Linq;
using Microsoft.Extensions.Options;
using Soap_pasda.Configurations;

namespace Soap_pasda.Parsers;

public class SoapResponseParser : ISoapPayloadExtractor
{
    private static readonly XNamespace SoapNamespace =
        "http://schemas.xmlsoap.org/soap/envelope/";

    private readonly string _payloadElementName;

    public SoapResponseParser(IOptions<SoapResponseSettings> options)
    {
        _payloadElementName = options.Value.PayloadElementName;
    }

    public string ExtractPayload(string soapResponse)
    {
        var document = XDocument.Parse(soapResponse);

        var soapBody = document.Root?.Element(SoapNamespace + "Body")
                       ?? throw new InvalidOperationException("SOAP Body not found.");

        var responseElement = soapBody
                                  .Descendants()
                                  .FirstOrDefault(element => element.Name.LocalName == _payloadElementName)
                              ?? throw new InvalidOperationException(
                                  $"Response element '{_payloadElementName}' not found.");

        var payload = responseElement.Value;

        if (string.IsNullOrWhiteSpace(payload))
            throw new InvalidOperationException("Response payload is empty.");

        return payload;
    }
}