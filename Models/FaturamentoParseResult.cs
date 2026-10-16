using System.Collections.Generic;
using System.Linq;

namespace LeitorXmlCBC.Models;

public sealed class FaturamentoParseResult
{
    public string CaminhoArquivo { get; init; } = "";
    public string NomeArquivo { get; init; } = "";
    public string Numero { get; init; } = "";
    public string Chave { get; init; } = "";
    public string Empresa { get; init; } = "";
    public string Centro { get; init; } = "";
    public string CnpjEmitente { get; init; } = "";
    public string Emissao { get; init; } = "";
    public string NatOp { get; init; } = "";
    public string Guia { get; init; } = "";
    public string CompradorNome { get; init; } = "";
    public string CompradorCnpj { get; init; } = "";
    public string CompradorCidade { get; init; } = "";
    public string CompradorUf { get; init; } = "";
    public IReadOnlyList<UcLinha> Linhas { get; init; } = [];

    public int QuantidadeUcs => Linhas.Count;
    public int TotalItens => Linhas.Select(l => l.CodigoItem).Distinct().Count();
    public decimal TotalQuantidade => Linhas.Sum(l => l.Quantidade);
    public decimal TotalValor => Linhas.Sum(l => l.Subtotal);

    public string DataNota =>
        DateTime.TryParse(Emissao, out var dt)
            ? dt.ToString("yyyy-MM-dd")
            : Emissao;

    public string TituloNota =>
        string.IsNullOrEmpty(Numero) ? "Nota" : $"Nota #{Numero}";

    public string ListaRotulo =>
        string.IsNullOrEmpty(Numero) ? NomeArquivo : Numero;

    public string ListaSubtitulo =>
        $"{EmissaoDisplay} · {CompradorNome} · {QuantidadeUcs} UCs";

    public string EmissaoDisplay =>
        DateTime.TryParse(Emissao, out var dt)
            ? dt.ToString("dd/MM/yyyy HH:mm")
            : Emissao;
}
