using System.Globalization;
using System.Xml.Linq;
using Soap_pasda.Models;

namespace Soap_pasda.Parsers;

public class FeriadoParser
{
    public List<Feriado> Parse(string xml)
    {
        var document = XDocument.Parse(xml);

        return document
            .Descendants("feriado")
            .Select(element => new Feriado
            {
                Data = DateOnly.ParseExact(
                    (string?)element.Attribute("data")
                    ?? throw new InvalidOperationException(
                        "Data do feriado não encontrada."
                    ),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture
                ),

                Mensagem = (string?)element.Attribute("mensagem")
                           ?? throw new InvalidOperationException(
                               "Mensagem do feriado não encontrada."
                           ),

                Comarca = (string?)element.Attribute("comarca"),

                Tipo = (string?)element.Attribute("tipo")
            })
            .ToList();
    }
}