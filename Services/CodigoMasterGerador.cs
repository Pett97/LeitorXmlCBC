namespace LeitorXmlCBC.Services;

public static class CodigoMasterGerador
{
    public static string Gerar(string codigoItem, string ud, string lote) =>
        $"M{codigoItem}H{ud}L{lote}";
}
