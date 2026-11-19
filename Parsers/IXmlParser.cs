namespace Soap_pasda.Parsers;

public interface IXmlParser<T>
{
    IReadOnlyList<T> Parse(string xml);
}