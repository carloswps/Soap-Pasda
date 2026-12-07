using System;
using System.Security.Cryptography.X509Certificates;

namespace Soap_pasda.Models;

public sealed record RetornoRequest(
    DateOnly DataRetorno,
    int Sequencial = 1,
    string? NomeArquivo = null
);

public sealed record RetornoRelatorio(
    string NomeArquivo,
    string? DataHora,
    string Codigo,
    string? Ocorrencia
);

public sealed record RetornoTitulo(
    IReadOnlyDictionary<string, string?> Atributos
);

public sealed record RetornoComarca(
    string CodigoMunicipio,
    IReadOnlyDictionary<string, string?> Header,
    IReadOnlyDictionary<string, string?> Trailer,
    IReadOnlyList<RetornoTitulo> Transacoes
);

public sealed record RetornoArquivo(
    string NomeArquivo,
    IReadOnlyList<RetornoComarca> Comarcas
);

public abstract record RetornoResultado(string NomeArquivo)
{
    public sealed record SemRetorno(string NomeArquivo, string? DataHora, string Codigo, string? Ocorrencia) : RetornoResultado(NomeArquivo);

    public sealed record ComTitulos(string NomeArquivo, IReadOnlyList<RetornoComarca> Comarcas) : RetornoResultado(NomeArquivo);
}

