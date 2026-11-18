using System.Xml.Linq;

namespace Soap_pasda.Parsers;

public class SoapResponseParser
{
    private static readonly XNamespace SoapNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

    public string ExtractPayload(string soapResponse)
    {
        var document = XDocument.Parse(soapResponse);

        var soapBody = document.Root?.Element(SoapNamespace + "Body");

        if (soapBody is null) throw new InvalidOperationException("SOAP Body not found");

        var responseElement = soapBody?.Descendants().FirstOrDefault(x => x.Name.LocalName == "resposta");

        if (responseElement is null) throw new InvalidOperationException("Response element not found");

        var payload = responseElement.Value;

        if (string.IsNullOrWhiteSpace(payload)) throw new InvalidOperationException("Response payload is empty");

        return payload;
    }
}