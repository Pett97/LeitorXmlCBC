using Avalonia.Controls;
using Avalonia.Interactivity;
using LeitorXmlCBC.ViewModels;

namespace LeitorXmlCBC;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private async void OnAdicionarClick(object? sender, RoutedEventArgs e) =>
        await _viewModel.AdicionarArquivosAsync(this);

    private void OnLimparClick(object? sender, RoutedEventArgs e) =>
        _viewModel.LimparLista();

    private async void OnBaixarXmlClick(object? sender, RoutedEventArgs e) =>
        await _viewModel.BaixarXmlAsync(this);

    private async void OnCopiarUdClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string ud }) return;
        await _viewModel.CopiarUdAsync(TopLevel.GetTopLevel(this), ud);
    }

    private async void OnCopiarCodigoMasterClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string codigo }) return;
        await _viewModel.CopiarCodigoMasterAsync(TopLevel.GetTopLevel(this), codigo);
    }

    private async void OnCopiarUcsClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: GrupoItemUdViewModel grupo }) return;
        await _viewModel.CopiarUcsArrayAsync(TopLevel.GetTopLevel(this), grupo);
    }

    private async void OnCopiarUcClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string uc }) return;
        await _viewModel.CopiarUcAsync(TopLevel.GetTopLevel(this), uc);
    }

    private void OnExpandirGrupoClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: GrupoItemUdViewModel grupo }) return;
        _viewModel.AlternarExpansaoGrupo(grupo);
    }
}
