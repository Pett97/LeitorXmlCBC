using LeitorXmlCBC.Services;

namespace LeitorXmlCBC.Models;

public sealed class GrupoItemUd
{
    public string Linha { get; init; } = "";
    public string CodigoItem { get; init; } = "";
    public string Descricao { get; init; } = "";
    public string Lote { get; init; } = "";
    public string Ud { get; init; } = "";
    public decimal ValorUnitario { get; init; }
    public decimal QuantidadeTotal { get; init; }
    public int NumeroCaixas { get; init; }
    public IReadOnlyList<string> UcCodigos { get; init; } = [];

    public string CodigoMaster =>
        CodigoMasterGerador.Gerar(CodigoItem, Ud, Lote);

    public string Categoria =>
        Descricao.Contains("MUN", StringComparison.OrdinalIgnoreCase) ? "Munição"
        : Descricao.Contains("CART", StringComparison.OrdinalIgnoreCase) ? "Cartucho"
        : Descricao.Contains("ESPOL", StringComparison.OrdinalIgnoreCase) ? "Espoleta"
        : "Produto";
}
