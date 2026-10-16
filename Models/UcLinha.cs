namespace LeitorXmlCBC.Models;

public sealed class UcLinha
{
    public string Linha { get; init; } = "";
    public string CodigoItem { get; init; } = "";
    public string Descricao { get; init; } = "";
    public string Lote { get; init; } = "";
    public string Ud { get; init; } = "";
    public string UcCodigo { get; init; } = "";
    public decimal Quantidade { get; init; }
    public decimal Valor { get; init; }
    public decimal Subtotal => Quantidade * Valor;
}
