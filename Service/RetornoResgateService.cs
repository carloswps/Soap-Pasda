using Soap_pasda.Client;
using Soap_pasda.Models;
using Soap_pasda.Parsers;
using Soap_pasda.Soap;

namespace Soap_pasda.Service;

public class RetornoResgateService
{

    private readonly ISoapClient _soapClient;
    private readonly ISoapPayloadExtractor _payloadExtractor;

    private readonly RetornoResgateEnvelopeBuilder _envelopeBuilder;
    private readonly RetornoParser _parse;

    public RetornoResgateService(ISoapClient soapClient, ISoapPayloadExtractor payloadExtractor, RetornoResgateEnvelopeBuilder envelopeBuilder, RetornoParser parse)
    {
        _soapClient = soapClient;
        _payloadExtractor = payloadExtractor;
        _envelopeBuilder = envelopeBuilder;
        _parse = parse;
    }

    public async Task<RetornoResultado> Consultar(RetornoRequest request, CancellationToken cancellationToken = default)
    {
        var soapEnvelope = _envelopeBuilder.Build(request);
        var soapResponse = await _soapClient.SendAsync(soapEnvelope, cancellationToken, RetornoResgateEnvelopeBuilder.SoapAction);
        var payload = _payloadExtractor.ExtractPayload(soapResponse);

        return _parse.Parse(payload);
    }

}
