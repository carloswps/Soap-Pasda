using System;
using System.Globalization;
using Microsoft.Extensions.Options;
using Soap_pasda.Configurations;

namespace Soap_pasda.Soap;

public class RetornoArquivoNomeBuilder
{
    private readonly SoapSettings _soapSettings;

    public RetornoArquivoNomeBuilder(IOptions<SoapSettings> soapSettings)
    {
        _soapSettings = soapSettings.Value;
    }

    public string Build(DateOnly dataRetorno, int sequencial)
    {
        if (sequencial is < 1 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(sequencial), "Sequencial must be between 1 and 9.");
        }

        return string.Create(
            CultureInfo.InvariantCulture,
            $"R{_soapSettings.CodigoApresentante}{dataRetorno:ddMM}.{dataRetorno:yy}{sequencial}"
        );
    }
}