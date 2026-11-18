using Soap_pasda.Client;
using Soap_pasda.Models;
using Soap_pasda.Parsers;

namespace Soap_pasda.Service;

public class FeriadoService
{
    private readonly FeriadoParser _feriadoParser;
    private readonly SoapClient _soapClient;
    private readonly SoapResponseParser _soapResponseParser;

    public FeriadoService(SoapClient soapClient, SoapResponseParser soapResponseParser, FeriadoParser feriadoParser)
    {
        _soapClient = soapClient;
        _soapResponseParser = soapResponseParser;
        _feriadoParser = feriadoParser;
    }

    public async Task<List<Feriado>> GetFeriados(int ano, CancellationToken cancellationToken = default)
    {
        var soapEnvelope = $"""
                            <?xml version="1.0" encoding="utf-8"?>
                            <soapenv:Envelope
                                xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                                xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                                xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/"
                                xmlns:prot="http://www.protesto.com.br/cra/webservice/protesto.php">

                                <soapenv:Header/>

                                <soapenv:Body>
                                    <prot:Feriados soapenv:encodingStyle="http://schemas.xmlsoap.org/soap/encoding/">
                                        <ano4 xsi:type="xsd:string">{ano}</ano4>
                                    </prot:Feriados>
                                </soapenv:Body>

                            </soapenv:Envelope>
                            """;


        var soapResponse = await _soapClient.SendAsync(soapEnvelope, cancellationToken);

        var payload = _soapResponseParser.ExtractPayload(soapResponse);
        return _feriadoParser.Parse(payload);
    }
}