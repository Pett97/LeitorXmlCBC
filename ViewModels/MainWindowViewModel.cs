using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using LeitorXmlCBC.Models;
using LeitorXmlCBC.Services;

namespace LeitorXmlCBC.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private FaturamentoParseResult? _notaSelecionada;
    private string _mensagemStatus = "Adicione um ou mais arquivos XML.";
    private string _termoBusca = "";
    private string _textoXml = "";
    private int _abaSelecionada;
    private List<GrupoItemUdViewModel> _gruposCompletos = [];

    public ObservableCollection<FaturamentoParseResult> Notas { get; } = new();
    public ObservableCollection<FaturamentoParseResult> NotasVisiveis { get; } = new();
    public ObservableCollection<GrupoItemUdViewModel> GruposItens { get; } = new();
    public ObservableCollection<ArquivoIgnorado> ArquivosIgnorados { get; } = new();

    public bool TemArquivosIgnorados => ArquivosIgnorados.Count > 0;

    public FaturamentoParseResult? NotaSelecionada
    {
        get => _notaSelecionada;
        set
        {
            if (!SetField(ref _notaSelecionada, value)) return;
            CarregarDetalheNota();
            NotificarCabecalho();
        }
    }

    public string MensagemStatus
    {
        get => _mensagemStatus;
        set => SetField(ref _mensagemStatus, value);
    }

    public string TermoBusca
    {
        get => _termoBusca;
        set
        {
            if (!SetField(ref _termoBusca, value)) return;
            AplicarFiltros();
        }
    }

    public string TextoXml
    {
        get => _textoXml;
        private set => SetField(ref _textoXml, value);
    }

    public int AbaSelecionada
    {
        get => _abaSelecionada;
        set => SetField(ref _abaSelecionada, value);
    }

    public bool TemNotaSelecionada => NotaSelecionada != null;

    public string Breadcrumb => NotaSelecionada == null
        ? "Notas"
        : $"Notas › {NotaSelecionada.TituloNota}";

    public string TituloNota => NotaSelecionada?.TituloNota ?? "—";
    public string BadgeStatus => "Processada";
    public string Fornecedor => "CBC";
    public string DataNota => NotaSelecionada?.DataNota ?? "—";
    public string TipoDocumento => string.IsNullOrEmpty(NotaSelecionada?.NatOp) ? "NF-e" : NotaSelecionada!.NatOp;
    public string ResumoMetadados => NotaSelecionada == null
        ? ""
        : $"Fornecedor: {Fornecedor}  |  Data: {DataNota}  |  Tipo: {TipoDocumento}  |  Total itens: {NotaSelecionada.TotalItens}  |  Total quantidade: {NotaSelecionada.TotalQuantidade:N0}";

    public string CabecalhoChave => NotaSelecionada?.Chave ?? "—";
    public string CabecalhoEmissao => NotaSelecionada?.EmissaoDisplay ?? "—";
    public string CabecalhoGuia => NotaSelecionada?.Guia ?? "—";
    public string CabecalhoEmitente => NotaSelecionada != null
        ? $"{NotaSelecionada.Empresa} / {NotaSelecionada.Centro} · CNPJ {NotaSelecionada.CnpjEmitente}"
        : "—";
    public string CabecalhoComprador => NotaSelecionada != null
        ? $"{NotaSelecionada.CompradorNome} · CNPJ {NotaSelecionada.CompradorCnpj} · {NotaSelecionada.CompradorCidade}/{NotaSelecionada.CompradorUf}"
        : "—";
    public string CabecalhoArquivo => NotaSelecionada?.NomeArquivo ?? "—";
    public string TotalValor => NotaSelecionada?.TotalValor.ToString("N2") ?? "0,00";

    public async Task AdicionarArquivosAsync(Window owner)
    {
        var storage = owner.StorageProvider;
        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Selecionar XML de faturamento CBC",
            AllowMultiple = true,
            FileTypeFilter =
            [
                new FilePickerFileType("XML") { Patterns = ["*.xml"] },
                FilePickerFileTypes.All,
            ],
        });

        if (files.Count == 0) return;

        var errosTecnicos = new List<string>();
        var adicionados = 0;
        var ignorados = 0;
        var tiposIgnorados = new HashSet<string>();

        foreach (var file in files)
        {
            var path = file.Path.LocalPath;
            var nomeArquivo = Path.GetFileName(path);
            try
            {
                var tipo = XmlTipoDetector.Detectar(path);
                if (tipo != XmlDocumentoTipo.CbcFaturamento)
                {
                    RegistrarArquivoIgnorado(nomeArquivo, tipo);
                    ignorados++;
                    tiposIgnorados.Add(XmlTipoDetector.RotuloTipo(tipo));
                    continue;
                }

                var result = CbcXmlParser.Parse(path);
                Notas.Add(result);
                adicionados++;
            }
            catch (Exception ex)
            {
                errosTecnicos.Add($"{nomeArquivo}: {ex.Message}");
                RegistrarArquivoIgnorado(nomeArquivo, XmlDocumentoTipo.Desconhecido, ex.Message);
                ignorados++;
                tiposIgnorados.Add("Erro");
            }
        }

        AplicarFiltrosNotas();

        if (NotaSelecionada == null && NotasVisiveis.Count > 0)
            NotaSelecionada = NotasVisiveis[0];

        MensagemStatus = MontarMensagemImportacao(adicionados, ignorados, tiposIgnorados, errosTecnicos);
    }

    public void LimparLista()
    {
        Notas.Clear();
        NotasVisiveis.Clear();
        NotaSelecionada = null;
        GruposItens.Clear();
        _gruposCompletos = [];
        TextoXml = "";
        ArquivosIgnorados.Clear();
        OnPropertyChanged(nameof(TemArquivosIgnorados));
        MensagemStatus = "Lista limpa. Adicione arquivos XML.";
    }

    private void RegistrarArquivoIgnorado(string nomeArquivo, XmlDocumentoTipo tipo, string? mensagem = null)
    {
        ArquivosIgnorados.Insert(0, new ArquivoIgnorado
        {
            NomeArquivo = nomeArquivo,
            TipoDetectado = XmlTipoDetector.RotuloTipo(tipo),
            Mensagem = mensagem ?? XmlTipoDetector.MensagemIncompativel(tipo),
            DataHora = DateTime.Now,
        });
        OnPropertyChanged(nameof(TemArquivosIgnorados));
    }

    private static string MontarMensagemImportacao(
        int adicionados,
        int ignorados,
        HashSet<string> tiposIgnorados,
        List<string> errosTecnicos)
    {
        var sufixoIgnorados = ignorados == 0
            ? ""
            : tiposIgnorados.Count == 1
                ? $" {ignorados} ignorado(s) ({tiposIgnorados.First()})."
                : $" {ignorados} ignorado(s).";

        if (adicionados == 0 && ignorados > 0)
            return $"Nenhum XML de faturamento importado.{sufixoIgnorados}";

        if (adicionados > 0 && ignorados == 0)
            return adicionados == 1
                ? "1 arquivo carregado."
                : $"{adicionados} arquivos carregados.";

        if (adicionados > 0 && ignorados > 0)
            return $"{adicionados} importado(s),{sufixoIgnorados}";

        if (errosTecnicos.Count > 0)
            return string.Join(" | ", errosTecnicos);

        return "Nenhum arquivo processado.";
    }

    public async Task BaixarXmlAsync(Window owner)
    {
        var nota = NotaSelecionada;
        if (nota == null || string.IsNullOrEmpty(nota.CaminhoArquivo) || !File.Exists(nota.CaminhoArquivo))
        {
            MensagemStatus = "Arquivo XML não disponível para download.";
            return;
        }

        var destino = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Salvar cópia do XML",
            SuggestedFileName = nota.NomeArquivo,
            FileTypeChoices =
            [
                new FilePickerFileType("XML") { Patterns = ["*.xml"] },
            ],
        });

        if (destino == null) return;

        File.Copy(nota.CaminhoArquivo, destino.Path.LocalPath, overwrite: true);
        MensagemStatus = "XML salvo com sucesso.";
    }

    public async Task CopiarUdAsync(TopLevel? topLevel, string ud)
    {
        if (topLevel?.Clipboard == null) return;
        await topLevel.Clipboard.SetTextAsync(ud);
        MensagemStatus = $"UD {ud} copiada.";
    }

    public async Task CopiarUcAsync(TopLevel? topLevel, string uc)
    {
        if (topLevel?.Clipboard == null || string.IsNullOrEmpty(uc)) return;
        await topLevel.Clipboard.SetTextAsync(uc);
        MensagemStatus = $"UC {uc} copiada.";
    }

    public async Task CopiarCodigoMasterAsync(TopLevel? topLevel, string codigo)
    {
        if (topLevel?.Clipboard == null) return;
        await topLevel.Clipboard.SetTextAsync(codigo);
        MensagemStatus = "Código master copiado.";
    }

    public async Task CopiarUcsArrayAsync(TopLevel? topLevel, GrupoItemUdViewModel? grupo)
    {
        if (topLevel?.Clipboard == null || grupo == null) return;
        if (grupo.Grupo.UcCodigos.Count == 0) return;
        await topLevel.Clipboard.SetTextAsync(grupo.TextoArrayUcs);
        MensagemStatus = $"{grupo.Grupo.UcCodigos.Count} UCs copiadas como array.";
    }

    public void AlternarExpansaoGrupo(GrupoItemUdViewModel? grupo) =>
        grupo?.AlternarExpansao();

    private void CarregarDetalheNota()
    {
        GruposItens.Clear();
        _gruposCompletos = [];
        TextoXml = "";

        if (NotaSelecionada == null) return;

        var grupos = NotaAgrupador.Agrupar(NotaSelecionada.Linhas);
        _gruposCompletos = grupos.Select(g => new GrupoItemUdViewModel(g)).ToList();
        AplicarFiltrosGrupos();

        try
        {
            if (!string.IsNullOrEmpty(NotaSelecionada.CaminhoArquivo) && File.Exists(NotaSelecionada.CaminhoArquivo))
                TextoXml = File.ReadAllText(NotaSelecionada.CaminhoArquivo);
            else
                TextoXml = "(Arquivo não encontrado no disco.)";
        }
        catch (Exception ex)
        {
            TextoXml = $"Erro ao ler XML: {ex.Message}";
        }
    }

    private void AplicarFiltros()
    {
        AplicarFiltrosNotas();
        AplicarFiltrosGrupos();
    }

    private void AplicarFiltrosNotas()
    {
        NotasVisiveis.Clear();
        foreach (var nota in Notas.Where(CorrespondeBuscaNota))
            NotasVisiveis.Add(nota);

        if (NotaSelecionada != null && !NotasVisiveis.Contains(NotaSelecionada))
        {
            NotaSelecionada = NotasVisiveis.FirstOrDefault();
        }
    }

    private void AplicarFiltrosGrupos()
    {
        GruposItens.Clear();
        foreach (var g in _gruposCompletos.Where(g => g.CorrespondeBusca(TermoBusca)))
            GruposItens.Add(g);
    }

    private bool CorrespondeBuscaNota(FaturamentoParseResult nota)
    {
        if (string.IsNullOrWhiteSpace(TermoBusca)) return true;
        var t = TermoBusca.Trim();
        return nota.Numero.Contains(t, StringComparison.OrdinalIgnoreCase)
            || nota.CompradorNome.Contains(t, StringComparison.OrdinalIgnoreCase)
            || nota.NomeArquivo.Contains(t, StringComparison.OrdinalIgnoreCase)
            || nota.Linhas.Any(l =>
                l.UcCodigo.Contains(t, StringComparison.OrdinalIgnoreCase)
                || l.Lote.Contains(t, StringComparison.OrdinalIgnoreCase)
                || l.Ud.Contains(t, StringComparison.OrdinalIgnoreCase));
    }

    private void NotificarCabecalho()
    {
        OnPropertyChanged(nameof(TemNotaSelecionada));
        OnPropertyChanged(nameof(Breadcrumb));
        OnPropertyChanged(nameof(TituloNota));
        OnPropertyChanged(nameof(DataNota));
        OnPropertyChanged(nameof(TipoDocumento));
        OnPropertyChanged(nameof(ResumoMetadados));
        OnPropertyChanged(nameof(CabecalhoChave));
        OnPropertyChanged(nameof(CabecalhoEmissao));
        OnPropertyChanged(nameof(CabecalhoGuia));
        OnPropertyChanged(nameof(CabecalhoEmitente));
        OnPropertyChanged(nameof(CabecalhoComprador));
        OnPropertyChanged(nameof(CabecalhoArquivo));
        OnPropertyChanged(nameof(TotalValor));
    }
}
