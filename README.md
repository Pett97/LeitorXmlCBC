# Leitor XML CBC

Aplicativo desktop para ler XML de **faturamento CBC** (elemento `Faturamento`), visualizar rastreabilidade **UD/UC** e copiar códigos com rapidez para outros sistemas.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Avalonia](https://img.shields.io/badge/Avalonia_UI-12-9B4F96)

## Para que serve

Os arquivos de faturamento da CBC concentram, em XML, informações de produto, lote, unidade de despacho (UD), unidades de consumo (UC) e valores — difíceis de consultar direto no arquivo.

O **Leitor XML CBC** importa esses XMLs, organiza as notas em uma lista e mostra os itens agrupados 

**Importante:** este app **não** lê NF-e padrão da SEFAZ. Se você adicionar um XML de NF-e, ele será ignorado e o motivo aparecerá na área de avisos.

## Funcionalidades

- **Importação** — selecione um ou vários XMLs com *Adicionar XML…*; as notas válidas entram na lista à esquerda.
- **Detalhe da nota** — número, status, comprador, totais e metadados; abas **Itens** e **Informações adicionais**.
- **Itens agrupados** — produto, lote e UD, com quantidade e indicação de categoria (munição, cartucho, espoleta, etc.).
- **Rastreio** — UD, lista de UCs e **código master** no formato `M{códigoItem}H{ud}L{lote}`.
- **Copiar para a área de transferência**
  - UD e código master (botões dedicados)
  - todas as UCs da linha como array: `[uc1,uc2,uc3,...]` (*Copiar UCs*)
  - uma UC por vez (clique no código; tooltip *Clique para copiar*)
- **Busca** — filtra notas e itens por texto (produto, lote, UD, UC, etc.).
- **Baixar XML** — salva o arquivo original da nota selecionada em outro local.
- **Arquivos ignorados** — aviso claro quando o formato não é faturamento CBC.

## Capturas de tela

Coloque as imagens em `docs/screenshots/` e descomente as linhas abaixo (ou substitua os caminhos).

> Sugestão de nomes: `tela-principal.png`, `itens-ud-uc.png`, `informacoes-adicionais.png`.

<!-- ![Tela principal — lista de notas e detalhe da nota](docs/screenshots/tela-principal.png) -->

<!-- ![Aba Itens — produtos, lote, UD, UCs e cópia](docs/screenshots/itens-ud-uc.png) -->

<!-- ![Aba Informações adicionais — comprador, chave, valores](docs/screenshots/informacoes-adicionais.png) -->

## Formato de XML aceito

- Documento com raiz **`Faturamento`** (schema de faturamento CBC com rastreio UD/UC).
- Não são aceitos: NF-e (`nfeProc`, `NFe`, etc.) e outros formatos não reconhecidos.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Como executar

```bash
git clone <url-do-repositorio>
cd LeitorXmlCBC
dotnet run
```

O app usa Avalonia com detecção de plataforma — funciona em Linux, Windows e macOS com o mesmo comando.

### Publicar (exemplo Linux x64)

```bash
dotnet publish -c Release -r linux-x64 --self-contained false
```

O executável ficará em `bin/Release/net10.0/linux-x64/publish/`.

## Tecnologias

- C# / .NET 10
- [Avalonia UI](https://avaloniaui.net/) 12 (desktop)

---

Ferramenta auxiliar para consulta e cópia de dados de faturamento CBC. Sugestões e melhorias podem ser enviadas via issues ou pull requests no repositório.
