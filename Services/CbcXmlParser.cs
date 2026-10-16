using System.Globalization;
using System.Xml.Linq;
using LeitorXmlCBC.Models;

namespace LeitorXmlCBC.Services;

public static class CbcXmlParser
{
    private static readonly XNamespace Ns = "http://cbc.com.br/sip/api/NFSchema.xsd";

    public static FaturamentoParseResult Parse(string filePath)
    {
        var doc = XDocument.Load(filePath);
        var root = doc.Root ?? throw new InvalidOperationException("XML sem elemento raiz.");

        var tipo = XmlTipoDetector.Detectar(doc);
        if (tipo != XmlDocumentoTipo.CbcFaturamento)
            throw new InvalidOperationException(XmlTipoDetector.MensagemIncompativel(tipo));

        if (root.Name != Ns + "Faturamento")
            throw new InvalidOperationException(XmlTipoDetector.MensagemIncompativel(XmlDocumentoTipo.Desconhecido));

        var nf = root.Element(Ns + "NF")
            ?? throw new InvalidOperationException("Elemento NF não encontrado.");

        var comprador = nf.Element(Ns + "Comprador");
        var endereco = comprador?.Element(Ns + "Endereco");

        var linhas = new List<UcLinha>();
        var itens = root.Element(Ns + "Itens");
        if (itens != null)
        {
            foreach (var item in itens.Elements(Ns + "Item"))
            {
                var linha = (item.Attribute("Linha")?.Value ?? "").Trim();
                var codigo = item.Attribute("Codigo")?.Value ?? "";
                var descricao = item.Attribute("Descricao")?.Value ?? "";

                foreach (var lote in item.Elements(Ns + "Lote"))
                {
                    var loteCodigo = lote.Attribute("Codigo")?.Value ?? "";
                    foreach (var ud in lote.Elements(Ns + "UD"))
                    {
                        var udCodigo = ud.Attribute("Codigo")?.Value ?? "";
                        foreach (var uc in ud.Elements(Ns + "UC"))
                        {
                            linhas.Add(new UcLinha
                            {
                                Linha = linha,
                                CodigoItem = codigo,
                                Descricao = descricao,
                                Lote = loteCodigo,
                                Ud = udCodigo,
                                UcCodigo = uc.Attribute("Codigo")?.Value ?? "",
                                Quantidade = ParseDecimal(uc.Attribute("Quantidade")?.Value),
                                Valor = ParseDecimal(uc.Attribute("Valor")?.Value),
                            });
                        }
                    }
                }
            }
        }

        return new FaturamentoParseResult
        {
            CaminhoArquivo = filePath,
            NomeArquivo = Path.GetFileName(filePath),
            Numero = ElementText(nf, "Numero"),
            Chave = nf.Attribute("Chave")?.Value ?? "",
            Empresa = ElementText(nf, "Empresa"),
            Centro = ElementText(nf, "Centro"),
            CnpjEmitente = ElementText(nf, "CNPJ"),
            Emissao = ElementText(nf, "Emissao"),
            NatOp = ElementText(nf, "NatOp"),
            Guia = ElementText(nf, "Guia"),
            CompradorNome = ElementText(comprador, "Nome"),
            CompradorCnpj = comprador?.Attribute("CNPJ")?.Value ?? "",
            CompradorCidade = ElementText(endereco, "Cidade"),
            CompradorUf = ElementText(endereco, "UF"),
            Linhas = linhas,
        };
    }

    private static string ElementText(XElement? parent, string localName)
    {
        if (parent == null) return "";
        return parent.Element(Ns + localName)?.Value ?? "";
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var d)
            ? d
            : 0;
    }
}
