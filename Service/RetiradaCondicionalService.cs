using System;
using Soap_pasda.Client;
using Soap_pasda.Models;
using Soap_pasda.Parsers;
using Soap_pasda.Soap;

namespace Soap_pasda.Service;

public class RetiradaCondicionalService
{
    private readonly ISoapClient _soapClient;
    private readonly ISoapPayloadExtractor _payloadExtractor;
    private readonly RetiradaCondicionalEnvelopeBuilder _envelopeBuilder;
    private readonly RetiradaCondicionalParser _parser;

    public RetiradaCondicionalService(RetiradaCondicionalParser parser, RetiradaCondicionalEnvelopeBuilder envelopeBuilder, ISoapPayloadExtractor payloadExtractor, ISoapClient soapClient)
    {
        _parser = parser;
        _envelopeBuilder = envelopeBuilder;
        _payloadExtractor = payloadExtractor;
        _soapClient = soapClient;
    }

    public async Task<RetiradaCondicionalResultado> Enviar(RetiradaCondicionalRequest request, CancellationToken cancellationToken = default)
    {
        var soapEnvelope = _envelopeBuilder.Build(request);
        var soapResponse = await _soapClient.SendAsync(soapEnvelope, cancellationToken, RetiradaCondicionalEnvelopeBuilder.SoapAction);

        var payload = _payloadExtractor.ExtractPayload(soapResponse);

        return _parser.Parse(payload);
    }
}

