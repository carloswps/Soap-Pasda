using System.Xml.Linq;

namespace Soap_pasda.Soap;

public class SoapEnvelopeBuilder : ISoapEnvelopeBuilder
{
    private const string SoapEncodingStyle =
        "http://schemas.xmlsoap.org/soap/encoding/";

    private static readonly XNamespace SoapNamespace =
        "http://schemas.xmlsoap.org/soap/envelope/";

    private static readonly XNamespace XsiNamespace =
        "http://www.w3.org/2001/XMLSchema-instance";

    private static readonly XNamespace XsdNamespace =
        "http://www.w3.org/2001/XMLSchema";

    public string Build(string operationName, string operationNamespace, IReadOnlyDictionary<string, string> parameters)
    {
        XNamespace operation = operationNamespace;

        var envelope = new XElement(
            SoapNamespace + "Envelope",
            new XAttribute(XNamespace.Xmlns + "xsi", XsiNamespace.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsd", XsdNamespace.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "soapenv", SoapNamespace.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "prot", operation.NamespaceName),
            new XElement(SoapNamespace + "Header"),
            new XElement(
                SoapNamespace + "Body",
                new XElement(
                    operation + operationName,
                    new XAttribute(SoapNamespace + "encodingStyle", SoapEncodingStyle),
                    parameters.Select(parameter =>
                        new XElement(
                            parameter.Key,
                            new XAttribute(XsiNamespace + "type", "xsd:string"),
                            parameter.Value)))));

        return $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n{envelope}";
    }
}