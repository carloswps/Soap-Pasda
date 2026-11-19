using System.Globalization;
using System.Xml.Linq;
using Soap_pasda.Models;

namespace Soap_pasda.Parsers;

public class FeriadoParser : IXmlParser<Feriado>
{
    private const string ElementName = "feriado";
    private const string DateFormat = "yyyy-MM-dd";

    public IReadOnlyList<Feriado> Parse(string xml)
    {
        var document = XDocument.Parse(xml);
        return document.Descendants(ElementName).Select(ParseElement).ToList();
    }

    private static Feriado ParseElement(XElement element)
    {
        return new Feriado
        {
            Data = DateOnly.ParseExact(
                element.RequiredAttribute("data"),
                DateFormat,
                CultureInfo.InvariantCulture),

            Mensagem = element.RequiredAttribute("mensagem"),
            Comarca = element.OptionalAttribute("comarca"),
            Tipo = element.OptionalAttribute("tipo")
        };
    }
}