namespace LeitorXmlCBC.Models;

public sealed class ArquivoIgnorado
{
    public string NomeArquivo { get; init; } = "";
    public string TipoDetectado { get; init; } = "";
    public string Mensagem { get; init; } = "";
    public DateTime DataHora { get; init; } = DateTime.Now;
}
