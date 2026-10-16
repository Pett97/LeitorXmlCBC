using System.Collections.ObjectModel;
using LeitorXmlCBC.Models;

namespace LeitorXmlCBC.ViewModels;

public sealed class GrupoItemUdViewModel : ViewModelBase
{
    private const int MaxUcsColapsado = 5;
    private bool _expandido;

    public GrupoItemUdViewModel(GrupoItemUd grupo)
    {
        Grupo = grupo;
        UcsExibidas = new ObservableCollection<string>();
        AtualizarUcsExibidas();
    }

    public GrupoItemUd Grupo { get; }

    public string Linha => Grupo.Linha;
    public string CodigoItem => Grupo.CodigoItem;
    public string Descricao => Grupo.Descricao;
    public string Lote => Grupo.Lote;
    public string Ud => Grupo.Ud;
    public string CodigoMaster => Grupo.CodigoMaster;
    public string Categoria => Grupo.Categoria;
    public decimal QuantidadeTotal => Grupo.QuantidadeTotal;
    public string QuantidadeDisplay => $"{Grupo.QuantidadeTotal:N0}";
    public string CaixasDisplay => $"({Grupo.NumeroCaixas} caixas)";
    public string TextoArrayUcs => $"[{string.Join(",", Grupo.UcCodigos)}]";

    public bool Expandido
    {
        get => _expandido;
        set
        {
            if (!SetField(ref _expandido, value)) return;
            AtualizarUcsExibidas();
            OnPropertyChanged(nameof(TemMaisUcs));
            OnPropertyChanged(nameof(TextoExpandir));
            OnPropertyChanged(nameof(MostrarExpandir));
            OnPropertyChanged(nameof(ChevronSymbol));
        }
    }

    public ObservableCollection<string> UcsExibidas { get; }

    public bool TemMaisUcs => Grupo.UcCodigos.Count > MaxUcsColapsado && !Expandido;
    public bool MostrarExpandir => Grupo.UcCodigos.Count > MaxUcsColapsado;
    public string TextoExpandir => $"+ {Grupo.UcCodigos.Count - MaxUcsColapsado} mais";
    public string ChevronSymbol => Expandido ? "▼" : "▶";

    public void AlternarExpansao() => Expandido = !Expandido;

    public bool CorrespondeBusca(string termo)
    {
        if (string.IsNullOrWhiteSpace(termo)) return true;
        termo = termo.Trim();
        return Descricao.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || CodigoItem.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || Lote.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || Ud.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || CodigoMaster.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || Grupo.UcCodigos.Any(u => u.Contains(termo, StringComparison.OrdinalIgnoreCase));
    }

    private void AtualizarUcsExibidas()
    {
        UcsExibidas.Clear();
        var fonte = Expandido || Grupo.UcCodigos.Count <= MaxUcsColapsado
            ? Grupo.UcCodigos
            : Grupo.UcCodigos.Take(MaxUcsColapsado);
        foreach (var uc in fonte)
            UcsExibidas.Add(uc);
    }
}
