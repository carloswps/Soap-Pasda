using System.Xml.Linq;
using Soap_pasda.Models;

namespace Soap_pasda.Parsers;

public class RetiradaCondicionalParser
{
    public RetiradaCondicionalResultado Parse(string xml)
    {
        var document = XDocument.Parse(xml);

        var relatorio = document.Root ?? throw new InvalidOperationException("XML inválido: elemento raiz não encontrado.");

        var nomeArquivo = relatorio.Elements().FirstOrDefault(el => el.Name.LocalName == "nome_arquivo")?.Value ?? string.Empty;

        var titulos = relatorio.Descendants().Where(el => el.Name.LocalName == "titulo").Select(ParseTitulo).ToList();

        return new RetiradaCondicionalResultado(nomeArquivo, titulos);
    }

    private static TituloRetiradaResultado ParseTitulo(XElement titulo)
    {
        var numeroTitulo = titulo.Elements().FirstOrDefault(el => el.Name.LocalName == "numero_titulo")?.Value ?? throw new InvalidOperationException("XML inválido: elemento 'numero_titulo' não encontrado.");

        var codigo = titulo.Elements().FirstOrDefault(el => el.Name.LocalName == "codigo")?.Value
            ?? throw new InvalidOperationException("XML inválido: elemento 'codigo' não encontrado.");

        var mensagemErro = titulo.Elements().FirstOrDefault(el => el.Name.LocalName == "msg_erro")?.Value;

        return new TituloRetiradaResultado(numeroTitulo, codigo ?? string.Empty, mensagemErro);
    }
}
