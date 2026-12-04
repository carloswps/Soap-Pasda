using Microsoft.Extensions.Options;
using Soap_pasda.Configurations;

namespace Soap_pasda.Soap;

public class RetiradaArquivoNomeBuilder
{
    private static readonly TimeZoneInfo SaoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    private readonly TimeProvider _timeProvider;
    private readonly SoapSettings _soapSettings;

    public RetiradaArquivoNomeBuilder(IOptions<SoapSettings> soapSettings, TimeProvider timeProvider)
    {
        _soapSettings = soapSettings.Value;
        _timeProvider = timeProvider;
    }

    public string Build(int sequencial)
    {
        if (sequencial is < 1 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(sequencial), "Sequencial must be between 1 and 9.");
        }

        var agora = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), SaoPaulo);
        return $"RC{_soapSettings.CodigoApresentante}{agora:ddMM}.{agora:yy}{sequencial}";
    }
}
