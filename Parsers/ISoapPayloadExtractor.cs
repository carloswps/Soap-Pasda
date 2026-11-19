namespace Soap_pasda.Parsers;

public interface ISoapPayloadExtractor
{
    string ExtractPayload(string soapResponse);
}