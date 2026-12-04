namespace Soap_pasda.Models;

public sealed record TituloRetirada(
    string NumeroProtocolo,
    DateOnly DataProtocolo,
    string NumeroTitulo,
    string NomeDevedor,
    decimal ValorTitulo
);

public sealed record CartorioRetirada(
    string NumeroCartorio, IReadOnlyList<TituloRetirada> Titulos);

public sealed record ComarcaRetirada(
    string CodigoMunicipio, IReadOnlyList<CartorioRetirada> Cartorios
);

public sealed record RetiradaCondicionalRequest(
     IReadOnlyList<ComarcaRetirada> Comarcas,
     int Sequencial = 1,
    string? NomeArquivo = null
);

public sealed record TituloRetiradaResultado(string NumeroTitulo, string Codigo, string? MensagemErro)
{
    public bool Aceito => Codigo.Length > 0 && Codigo.All(c => c == '0');
}

public sealed record RetiradaCondicionalResultado(
    string NomeArquivo, IReadOnlyList<TituloRetiradaResultado> Titulos);