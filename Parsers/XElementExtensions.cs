using System.Xml.Linq;

namespace Soap_pasda.Parsers;

public static class XElementExtensions
{
    public static string RequiredAttribute(this XElement element, string attributeName)
    {
        return (string?)element.Attribute(attributeName) ??
               throw new InvalidOperationException(
                   $"Attribute '{attributeName}' not found. Element: {element.Name.LocalName}");
    }

    public static string? OptionalAttribute(this XElement element, string name)
    {
        return (string?)element.Attribute(name);
    }
}