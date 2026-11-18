namespace Soap_pasda.Models;

public class Feriado
{
    public DateOnly Data { get; set; }

    public string Mensagem { get; set; } = string.Empty;

    public string? Comarca { get; set; }

    public string? Tipo { get; set; }
}