using System.Globalization;

namespace Soap_pasda.Soap;

public class FeriadoEnvelopeBuilder
{
    private const string OperationName = "Feriados";
    private const string OperationNamespace = "http://www.protesto.com.br/cra/webservice/protesto.php";
    private const string AnoParameterName = "ano4";

    private readonly ISoapEnvelopeBuilder _envelopeBuilder;

    public FeriadoEnvelopeBuilder(ISoapEnvelopeBuilder envelopeBuilder)
    {
        _envelopeBuilder = envelopeBuilder;
    }

    public string Build(int ano)
    {
        return _envelopeBuilder.Build(OperationName, OperationNamespace,
            new Dictionary<string, string> { { AnoParameterName, ano.ToString(CultureInfo.InvariantCulture) } });
    }
}