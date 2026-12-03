namespace Soap_pasda.Client;

public class SoapFaultException : Exception
{
    public string? FaultCode { get; }

    public SoapFaultException(string? faultCode, string message) : base(message)
    {
        FaultCode = faultCode;
    }
}
