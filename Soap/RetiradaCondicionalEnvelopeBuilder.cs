using System.Globalization;
using System.Xml.Linq;
using Soap_pasda.Models;

namespace Soap_pasda.Soap;

public class RetiradaCondicionalEnvelopeBuilder
{
    public const string OperationName = "Retirada_Condicional";
    public const string SoapAction = "http://www.protesto.com.br#Retirada_Condicional";

    private const string OperationNamespace = "http://www.protesto.com.br/cra/webservice/protesto.php";
    private const string ArquivoParameterName = "user_arq";
    private const string DadosParameterName = "user_dados";
    private const string DataProtocoloFormat = "ddMMyyyy";
    private const string ValorTituloFormat = "0.00";

    private readonly ISoapEnvelopeBuilder _envelopeBuilder;
    private readonly RetiradaArquivoNomeBuilder _arquivoNomeBuilder;

    public RetiradaCondicionalEnvelopeBuilder(
        ISoapEnvelopeBuilder envelopeBuilder,
        RetiradaArquivoNomeBuilder arquivoNomeBuilder)
    {
        _envelopeBuilder = envelopeBuilder;
        _arquivoNomeBuilder = arquivoNomeBuilder;
    }

    public string Build(RetiradaCondicionalRequest request)
    {
        var nomeArquivo = request.NomeArquivo ?? _arquivoNomeBuilder.Build(request.Sequencial);

        return _envelopeBuilder.Build(
            OperationName,
            OperationNamespace,
            new Dictionary<string, string>
            {
                [ArquivoParameterName] = nomeArquivo,
                [DadosParameterName] = BuildSustacaoXml(request.Comarcas)
            });
    }

    public static string BuildSustacaoXml(IReadOnlyList<ComarcaRetirada> comarcas)
    {
        var sustacao = new XElement(
            "sustacao",
            comarcas.Select(comarca =>
                new XElement(
                    "comarca",
                    new XElement("CodMun", comarca.CodigoMunicipio),
                    comarca.Cartorios.Select(cartorio =>
                        new XElement(
                            "cartorio",
                            new XElement("numero_cartorio", cartorio.NumeroCartorio),
                            cartorio.Titulos.Select(titulo =>
                                new XElement(
                                    "titulo",
                                    new XElement("numero_protocolo", titulo.NumeroProtocolo),
                                    new XElement("data_protocolo",
                                        titulo.DataProtocolo.ToString(DataProtocoloFormat, CultureInfo.InvariantCulture)),
                                    new XElement("numero_titulo", titulo.NumeroTitulo),
                                    new XElement("nome_devedor", titulo.NomeDevedor),
                                    new XElement("valor_titulo",
                                        titulo.ValorTitulo.ToString(ValorTituloFormat, CultureInfo.InvariantCulture)))))))));

        return sustacao.ToString(SaveOptions.DisableFormatting);
    }
}