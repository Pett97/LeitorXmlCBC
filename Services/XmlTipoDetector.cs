using System.Xml.Linq;

namespace LeitorXmlCBC.Services;

public static class XmlTipoDetector
{
    private static readonly XNamespace NsCbc = "http://cbc.com.br/sip/api/NFSchema.xsd";
    private static readonly XNamespace NsNfe = "http://www.portalfiscal.inf.br/nfe";

    public static XmlDocumentoTipo Detectar(string filePath)
    {
        var doc = XDocument.Load(filePath);
        return Detectar(doc);
    }

    public static XmlDocumentoTipo Detectar(XDocument doc)
    {
        var root = doc.Root;
        if (root == null) return XmlDocumentoTipo.Desconhecido;

        if (root.Name == NsCbc + "Faturamento")
            return XmlDocumentoTipo.CbcFaturamento;

        if (root.Name.Namespace == NsNfe
            || root.Name.LocalName is "nfeProc" or "NFe" or "enviNFe" or "procNFe")
            return XmlDocumentoTipo.NFe;

        if (root.Descendants().Any(e => e.Name.Namespace == NsNfe && e.Name.LocalName == "infNFe"))
            return XmlDocumentoTipo.NFe;

        return XmlDocumentoTipo.Desconhecido;
    }

    public static string RotuloTipo(XmlDocumentoTipo tipo) => tipo switch
    {
        XmlDocumentoTipo.NFe => "NF-e",
        XmlDocumentoTipo.CbcFaturamento => "Faturamento CBC",
        _ => "Desconhecido",
    };

    public static string MensagemIncompativel(XmlDocumentoTipo tipo) => tipo switch
    {
        XmlDocumentoTipo.NFe =>
            "Este arquivo é NF-e (nota fiscal eletrônica). Este app lê o XML de faturamento CBC com rastreio UD/UC (elemento Faturamento).",
        XmlDocumentoTipo.Desconhecido =>
            "Formato não reconhecido. Esperado: XML de faturamento CBC (elemento Faturamento).",
        _ => "Arquivo incompatível.",
    };
}
