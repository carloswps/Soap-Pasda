using Soap_pasda.Models;

namespace Soap_pasda.Soap;

public class RetornoEnvelopeBuilder
{
    public const string OperationName = "Retorno";
    public const string SoapAction = "http://www.protesto.com.br#Retorno";

    private const string OperationNamespace = "http://www.protesto.com.br/cra/webservice/protesto.php";
    private const string ArquivoParameterName = "user_arq";

    private readonly ISoapEnvelopeBuilder _envelopeBuilder;
    private readonly RetornoArquivoNomeBuilder _arquivoNomeBuilder;

    public RetornoEnvelopeBuilder(
        ISoapEnvelopeBuilder envelopeBuilder,
        RetornoArquivoNomeBuilder arquivoNomeBuilder)
    {
        _envelopeBuilder = envelopeBuilder;
        _arquivoNomeBuilder = arquivoNomeBuilder;
    }

    public string Build(RetornoRequest request)
    {
        var nomeArquivo = request.NomeArquivo
            ?? _arquivoNomeBuilder.Build(request.DataRetorno, request.Sequencial);

        return _envelopeBuilder.Build(
            OperationName,
            OperationNamespace,
            new Dictionary<string, string>
            {
                [ArquivoParameterName] = nomeArquivo
            });
    }
}