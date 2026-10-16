using LeitorXmlCBC.Models;

namespace LeitorXmlCBC.Services;

public static class NotaAgrupador
{
    public static IReadOnlyList<GrupoItemUd> Agrupar(IReadOnlyList<UcLinha> linhas)
    {
        return linhas
            .GroupBy(l => (l.Linha, l.CodigoItem, l.Lote, l.Ud))
            .Select(g =>
            {
                var first = g.First();
                var ucs = g.Select(x => x.UcCodigo).ToList();
                return new GrupoItemUd
                {
                    Linha = first.Linha,
                    CodigoItem = first.CodigoItem,
                    Descricao = first.Descricao,
                    Lote = first.Lote,
                    Ud = first.Ud,
                    ValorUnitario = first.Valor,
                    QuantidadeTotal = g.Sum(x => x.Quantidade),
                    NumeroCaixas = g.Count(),
                    UcCodigos = ucs,
                };
            })
            .OrderBy(g => g.Linha)
            .ThenBy(g => g.Lote)
            .ThenBy(g => g.Ud)
            .ToList();
    }
}
