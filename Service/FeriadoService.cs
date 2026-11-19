using Soap_pasda.Client;
using Soap_pasda.Models;
using Soap_pasda.Parsers;
using Soap_pasda.Soap;

namespace Soap_pasda.Service;

public class FeriadoService
{
    private readonly FeriadoEnvelopeBuilder _envelopeBuilder;
    private readonly IXmlParser<Feriado> _feriadoParser;
    private readonly ISoapPayloadExtractor _payloadExtractor;
    private readonly ISoapClient _soapClient;

    public FeriadoService(
        ISoapClient soapClient,
        ISoapPayloadExtractor payloadExtractor,
        IXmlParser<Feriado> feriadoParser,
        FeriadoEnvelopeBuilder envelopeBuilder)
    {
        _soapClient = soapClient;
        _payloadExtractor = payloadExtractor;
        _feriadoParser = feriadoParser;
        _envelopeBuilder = envelopeBuilder;
    }

    public async Task<IReadOnlyList<Feriado>> GetFeriados(
        int ano,
        CancellationToken cancellationToken = default)
    {
        var soapEnvelope = _envelopeBuilder.Build(ano);

        var soapResponse = await _soapClient.SendAsync(
            soapEnvelope, cancellationToken);

        var payload = _payloadExtractor.ExtractPayload(soapResponse);

        return _feriadoParser.Parse(payload);
    }
}