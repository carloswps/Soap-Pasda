using Soap_pasda.Models;
using System.Xml.Linq;

namespace Soap_pasda.Parsers;

public class RetornoParser
{
    public RetornoResultado Parse(string xml)
    {
        var document = XDocument.Parse(xml);
        var root = document.Root
            ?? throw new InvalidOperationException("XML inválido: elemento raiz não encontrado.");

        return root.Name.LocalName switch
        {
            "relatorio" => ParseRelatorio(root),
            "retorno" => ParseArquivo(root),
            _ => throw new InvalidOperationException($"Raiz inesperada: {root.Name.LocalName}")
        };
    }

    private static RetornoResultado ParseRelatorio(XElement relatorio)
    {
        string? Value(string name) =>
            relatorio.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value;

        return new RetornoResultado.SemRetorno(
            Value("nome_arquivo") ?? string.Empty,
            Value("datahora"),
            Value("codigo") ?? string.Empty,
            Value("ocorrencia"));
    }

    private static RetornoResultado ParseArquivo(XElement retorno)
    {
        var nomeArquivo = retorno.Elements()
            .FirstOrDefault(e => e.Name.LocalName == "nome_arquivo")?.Value ?? string.Empty;

        var comarcas = retorno.Elements()
            .Where(e => e.Name.LocalName == "comarca")
            .Select(ParseComarca)
            .ToList();

        return new RetornoResultado.ComTitulos(nomeArquivo, comarcas);
    }

    private static RetornoComarca ParseComarca(XElement comarca)
    {
        var codigoMunicipio = (string?)comarca.Attribute("CodMun")
            ?? comarca.Elements().FirstOrDefault(e => e.Name.LocalName == "CodMun")?.Value
            ?? string.Empty;

        static IReadOnlyDictionary<string, string?> Attrs(XElement? el) =>
            el?.Attributes().ToDictionary(a => a.Name.LocalName, a => (string?)a.Value)
                ?? new Dictionary<string, string?>();

        return new RetornoComarca(
            codigoMunicipio,
            Attrs(comarca.Elements().FirstOrDefault(e => e.Name.LocalName == "hd")),
            Attrs(comarca.Elements().FirstOrDefault(e => e.Name.LocalName == "tl")),
            comarca.Elements().Where(e => e.Name.LocalName == "tr").Select(tr => new RetornoTitulo(Attrs(tr))).ToList());
    }
}