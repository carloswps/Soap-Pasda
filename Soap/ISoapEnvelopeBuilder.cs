namespace Soap_pasda.Soap;

public interface ISoapEnvelopeBuilder
{
    string Build(
        string operationName, string operationNamespace, IReadOnlyDictionary<string, string> parameters);
}