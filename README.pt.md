# NewLife.Map - Biblioteca unificada de mapas

![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.Map?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.Map?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.Map?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.Map?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.Map/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.Map/actions/workflows/test.yml)
[![locales](https://img.shields.io/badge/locales-11-2ea44f?logo=dotnet)](Doc/多语言本地化.md)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.Map?logo=github)](https://github.com/NewLifeX/NewLife.Map/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> Esta tradução pode estar desatualizada em relação à [versão em inglês](README.md), que é a referência.

NewLife.Map é uma biblioteca de componentes de mapas que unifica Baidu, AMap, Tencent, Tianditu e a plataforma empresarial de API de mapas por trás de uma única interface. Ela oculta as diferenças entre fornecedores e oferece geocodificação, geocodificação reversa, cálculo de distância, conversão de coordenadas e disjuntor de múltiplas chaves.

Origem: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## Estrutura do repositório
| Projeto | Papel | Descrição |
| ---- | ---- | ---- |
| `NewLife.Map` | Biblioteca de componentes de mapas (pacote NuGet) | Interface unificada `IMap` + adaptadores multifornecedor + conversão de coordenadas + disjuntor de chaves |
| `MapApi` | Plataforma empresarial de API de mapas (serviço web) | Agregação multifornecedor + cache GeoHash multinível + painel administrativo Cube |
| `XUnitTest` | Testes unitários | Testes de geocodificação / geocodificação reversa / distância / conversão de coordenadas por fornecedor (os casos de integração com serviços reais são ignorados por padrão) |

## Documentação
- [Requisitos](Doc/需求文档.md) — visão, objetivos principais, requisitos funcionais, lista de adiamentos
- [Lista de recursos](Doc/功能清单.md) — códigos de módulo/recurso com rastreamento tridimensional (implementação/testes/comentários)
- [Arquitetura](Doc/架构设计.md) — camadas, componentes, fluxos principais e decisões de projeto
- [Análise competitiva](Doc/竞品分析.md) — matriz comparativa e análise de lacunas frente a Geocoding.net / ProjNET / wrappers nacionais de fornecedor único

## Recursos
- Interface unificada `IMap` que oculta as diferenças entre Baidu / AMap / Tencent / Tianditu / auto-hospedado corporativo (NewLifeMap); trocar de fornecedor não exige alterações de código
- Geocodificação (endereço → coordenadas) / geocodificação reversa (coordenadas → endereço), mesclando automaticamente as informações semânticas dos POIs para completar os componentes do endereço
- Distância da rota / tempo de direção, com os parâmetros de estratégia específicos de cada fornecedor abstraídos
- Consultas de divisões administrativas (AMap / Tencent), pesquisa de POI / região (Baidu / Tianditu), localização por IP (Baidu / Tencent / resolução on-line da plataforma)
- Conversão de sistemas de coordenadas: fórmulas off-line integradas para WGS84 / GCJ02 / BD09 + conversão em lote on-line do fornecedor (o mapeamento from/to especial do Baidu é encapsulado)
- Rotação de múltiplas chaves com disjuntor automático + recuperação programada; uma chave limitada ou banida não afeta a disponibilidade geral
- Limitação de taxa por token bucket via `MaxQps` e estatísticas de requisições (total / taxa de sucesso / latência média), evitando que uma chave seja banida por requisições de alta frequência
- Lançamento opcional de exceções via `ThrowException`, facilitando o tratamento unificado nas camadas superiores
- Vários frameworks de destino: net45 / net461 / netstandard2.0 / netstandard2.1 (compatível com projetos legados e .NET moderno)
- Assinado com nome forte, adequado para reflexão e sistemas de plugins
- Localização em tempo de execução integrada: 11 idiomas com o inglês como origem e fallback; mensagens de exceção, logs e metadados do assembly são traduzidos por tabelas de idioma de tempo de compilação
- Integração com o registro Stardust: o provedor `NewLifeMap` descobre automaticamente os endereços dos servidores, permitindo alternância transparente entre múltiplas instâncias / implantações azul-verde

## Instalação
```bash
# Estável
dotnet add package NewLife.Map
# Pré-visualização (baseada em data)
dotnet add package NewLife.Map --prerelease
```

## Início rápido
```csharp
using NewLife.Map;
using NewLife.Data;

// Escolha um fornecedor concreto (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // Separe várias chaves por vírgulas

// 1. Geocodificação direta: endereço -> coordenadas
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. Geocodificação reversa: coordenadas -> endereço
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. Distância (direção)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. Conversão de coordenadas (fórmulas off-line)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> As coordenadas devem usar coordenadas esféricas (longitude/latitude); a saída é um ponto no sistema de coordenadas BD09.

## Criação dinâmica pela fábrica
```csharp
var m1 = Map.Create("Baidu");           // Corresponde automaticamente ao sufixo *Map
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// Ou criar pela enumeração
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` é definido após a instanciação; várias chaves são separadas por vírgulas e rotacionadas internamente.

## Provedores de mapas
| Provedor | Classe | Principais recursos | Observações |
| ------ | ---- | -------- | ---- |
| Mapas Baidu | `BaiduMap` | Geocodificação / geocodificação reversa / distância / pesquisa de POI / localização por IP / conversão de coordenadas (on-line + off-line) | `KeyName=ak` |
| AMap | `AMap` | Geocodificação / geocodificação reversa / distância / divisões administrativas | `KeyName=key` |
| Mapas Tencent | `WeMap` | Geocodificação / geocodificação reversa / distância / localização por IP / divisões administrativas | `KeyName=key` |
| Tianditu | `TianDiTu` | Geocodificação / geocodificação reversa / distância (com pontos de passagem) / pesquisa de POI | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | Geocodificação / geocodificação reversa (open source, gratuito, sem chave, WGS84) | Nenhuma chave necessária |
| Plataforma NewLife Map | `NewLifeMap` | API de agregação empresarial (conecta-se à plataforma MapApi) | Descoberta de serviços via Stardust |

> Para adicionar um provedor, consulte «Estender um novo provedor de mapas» abaixo e siga o padrão AMap/BaiduMap.

## Conversão de sistemas de coordenadas
| Nome | Descrição | Provedores comuns |
| ---- | -------- | ---- |
| WGS84 | Padrão GPS internacional | Posicionamento bruto do dispositivo |
| GCJ02 | Deslocamento aplicado pelo Departamento Estatal de Levantamento e Cartografia | AMap / Tencent / a maioria dos mapas on-line chineses |
| BD09 | Deslocamento do Baidu | Baidu |

```csharp
// Conversão por fórmula off-line, sem consumir cota do provedor
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Conversão em lote on-line do Baidu, índices from/to já encapsulados
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## Rotação de múltiplos AppKey e disjuntor
- Passe `AppKey="k1,k2,k3"`; cada requisição incrementa um índice e usa o resto para rotacionar
- Quando uma resposta corresponde a palavras-chave de invalidação (como `TOO_FREQUENT` / `LIMIT` / `INVALID`), `RemoveKey()` é chamado para retirar temporariamente essa chave
- As chaves retiradas entram em `_pendingKeys` e são verificadas por um temporizador `TimerX`, sendo restauradas automaticamente no vencimento
- Política de tempo de recuperação: atualmente fornecida pelo chamador (por exemplo, 1 hora)

## Plataforma de agregação NewLifeMap
`NewLifeMap` aponta para a plataforma integrada `MapApi` de API de mapas empresarial. A plataforma agrega vários provedores e armazena os resultados em cache, de modo que os clientes não precisam conhecer as diferenças subjacentes.

```csharp
// Opção 1: especificar o servidor diretamente
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// Opção 2: injeção de dependência + resolução automática de endereços pelo registro Stardust
services.AddSingleton<IMap, NewLifeMap>();
// O construtor NewLifeMap(IServiceProvider) tenta: IRegistry -> StarFactory
```

- O `ApiHttpClient` vinculado atualiza automaticamente a lista de endereços de servidores, permitindo alternância transparente durante implantações MapApi com múltiplas réplicas / azul-verde
- A plataforma expõe os endpoints unificados `GET /Map/Geo`, `/Map/ReverseGeo` (geocodificação reversa), `/Map/GeoAddress` (geocodificação direta) e `/Map/Distance` (distância); um cache GeoHash de quatro níveis (6–9 caracteres) reduz as chamadas aos provedores

## Tratamento de erros
- Padrão: uma resposta sem sucesso não lança exceção; o método retorna `null`
- Com `map.ThrowException = true;`, uma `Exception` é lançada para captura unificada na camada externa
- Informações de depuração da última requisição: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## Visão geral da API
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
Extensões (específicas do provedor):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // Pesquisa de POI / região de BaiduMap / Tianditu
Task<IList<GeoArea>> GetAreaAsync(...);       // Divisões administrativas do AMap
Task<IDictionary<string, object?>> IpLocationAsync(...); // Localização por IP de BaiduMap / WeMap
```

## Estender um novo provedor de mapas
1. Crie uma classe `XXXMap : Map, IMap`
2. Defina `Server` / `KeyName`
3. Substitua `InvokeAsync<T>` para analisar a estrutura de resposta unificada e os códigos de erro do provedor
4. Implemente `GetGeoAsync` / `GetReverseGeoAsync` / outros recursos necessários
5. Se houver sinais específicos do provedor de limitação de taxa / invalidação, substitua `IsValidKey` para retornar true e acionar a retirada temporária
6. Registre no construtor estático de `MapFactory` com `Register<XXXMap>(MapKinds.XXX)`
7. Envie testes unitários cobrindo a funcionalidade principal e os casos limite

## Testes unitários
O repositório contém o projeto `XUnitTest`; a solução é `NewLife.Map.slnx` (novo formato XML do VS 2026 / .NET 10):
- Por padrão, executa **testes determinísticos**: 84 casos; um serviço stub HTTP local cobre a construção de URL e a análise de respostas de cada provedor; a execução leva cerca de 0,4–1 segundo e funciona de forma estável em todos os RIDs (incluindo CI)
- Os testes on-line com provedores reais / OSM / plataforma são marcados como `Category=Integration` e **ignorados por padrão** via `IntegrationFact`; «Executar tudo» no Gerenciador de Testes do VS se comporta como `dotnet test`
- Para habilitar os testes de integração: defina primeiro a variável de ambiente `NEWLIFE_MAP_INTEGRATION=1` e execute com `--filter "Category=Integration"`
- Mantenha as chaves reais em segredos de usuário locais ou variáveis de ambiente; nunca as confirme no repositório

Execução (Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # Opcional: integração em ambiente real
```

## Compilação
```bash
dotnet build -c Release
```
A saída (build multiframework) fica em `Bin/`.

## Testes de compatibilidade (CI)
Acionados em push / PR, cobrindo os principais RIDs:
- Matriz de testes unitários: win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch, emulação QEMU + SDK .NET Loongson, consulte `test.yml`)
- Matriz de smoke NativeAOT: os mesmos quatro RIDs (projeto `AotSmoke`, 19 cenários), consulte `aot.yml`

## Roteiro / TODO
> Tudo concluído em 2026-08-04: limitação de taxa concorrente (MAP-12), métricas de falha (MAP-13), comparação de benchmark (MAP-14)

## Versionamento
Versão principal = mudanças de compatibilidade; versão secundária = novos recursos; revisão = correções / otimizações. `VersionSuffix` carrega uma data para facilitar a identificação da build.

## Contribuição
Issues / PRs são bem-vindos: bugs, otimizações de desempenho, suporte a mais mapas, documentação e testes. Antes de enviar, leia `.github/copilot-instructions.md` para manter o estilo de código consistente.

## Mapa do ecossistema

O ecossistema NewLife organiza-se em camadas por dependências, com versões e lançamentos independentes para cada projeto. O mapa seguinte é idêntico, palavra por palavra, em todos os repositórios NewLife; cada projeto apresenta ligações para o seu repositório de código e para o pacote NuGet correspondente.

| Projeto | O que faz | Transferências |
| --- | --- | --- |
| **Base fundamental** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | A biblioteca central do ecossistema NewLife: reúne, de forma unificada, registo de eventos, configuração, cache, rede, serialização, agendamento e rastreio APM, com elevado desempenho e baixa alocação. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware de dados .NET de elevado desempenho: usa cache multinível, fragmentação automática de tabelas e bases de dados e consultas fortemente tipadas para suportar tabelas individuais de dezenas de mil milhões de linhas, com compatibilidade com dezenas de motores de bases de dados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Biblioteca de comunicações de rede .NET de elevado desempenho, com suporte para TCP/UDP e SRMP; medições numa única máquina registam 1,77 milhões de pps e 4 milhões de ligações persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unificado de comunicação remota para .NET: suporta RPC, envio de dados em fluxo, envio de comandos para dispositivos e atualizações automáticas através de SRMP, HTTP e WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de serviços multiplataforma para aplicações .NET de longa duração: instala o programa como serviço do sistema e gere de forma unificada o arranque, a paragem, a monitorização, o reinício e a autorrecuperação. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Conjunto de modelos `dotnet new` para projetos NewLife: abrange painéis de administração, WebApi, camada de dados, tarefas em segundo plano, daemons do sistema e serviços de rede. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Armazenamento de dados e mensagens** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Cliente Redis para .NET de elevado desempenho: latência na ordem dos microssegundos, pool de ligações e filas de mensagens integrados, com adaptação ao Redis da Alibaba Cloud, Tencent Cloud e Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Cliente RocketMQ .NET totalmente gerido: suporta Remoting e gRPC, não tem dependências de terceiros e é compatível com o Apache RocketMQ e com vários serviços de filas de mensagens na nuvem. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementação do protocolo MQTT sem dependências de terceiros: o mesmo pacote fornece cliente e broker, abrange as versões 3.1 a 5.0 e inclui clusters, bridge e motor de regras. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de dados híbrida em C# puro: funciona em modo incorporado ou em rede e combina num único motor armazenamento relacional, séries temporais, filas de mensagens e chave-valor; basta copiar a pasta para criar cópias de segurança e migrar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver ADO.NET MySQL em C# puro, sem dependências de terceiros: melhora o débito com escritas em lote canalizadas e assincronismo de ponta a ponta, e suporta XCode e EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine em C# puro: seleciona automaticamente REST, WebSocket ou RPC nativo conforme o endereço; os dois primeiros dispensam bibliotecas dinâmicas locais. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET em C# puro e sem dependências de terceiros: um único pacote é compatível com PrestoDB e Trino, dá prioridade à adaptação ao XCode e suporta EF Core/EF6 em modo apenas de leitura. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e distribuído** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infraestrutura de desenvolvimento rápido de back office para .NET: ao definir uma entidade, obtém-se um painel de administração com permissões de utilizador e API normalizada, com SSO, servidor OAuth e suporte multi-inquilino integrados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Tema de front-end Vue 3 + Element Plus para o Cube: depois de definir os controladores e os metadados dos campos no back end, obtêm-se páginas CRUD prontas a usar, com suporte para sobreposições parciais e montagem em micro frontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Tema de front-end React 19 + Ant Design 6 para o Cube: gera listas e formulários a partir dos metadados dos campos do back end; em conjunto com o NewLife.Cube, basta referenciar o pacote para obter um painel de administração completo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Plataforma única para registo e descoberta de serviços, configuração, monitorização, publicação e gateway de aplicações distribuídas: basta acrescentar duas linhas de código à aplicação e instalar um agente em cada nó para ficar integrada. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plataforma distribuída de agendamento de tarefas e processamento de dados em tempo real, totalmente em .NET: divide grandes tarefas em partições paralelas e repete automaticamente as tentativas falhadas; do lado do negócio, basta escrever um Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaces e visão** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Biblioteca de base de IA de código aberto para .NET: integra 47 fornecedores de serviços de modelos através da interface unificada IChatClient e oferece chamadas a funções, MCP, multimodalidade e capacidades multiagente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Conjunto de código aberto formado por um sistema padrão de conversação Web e um gateway de IA baseados no NewLife.AI: oferece conversas com vários modelos, gestão de competências e de consumo, e pode ser implementado de forma autónoma ou incorporado no ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Biblioteca de base de imagens para .NET, totalmente gerida: realiza codificação e descodificação de vários formatos, processamento de píxeis e renderização 2D sem necessidade de componentes gráficos do sistema, com suporte para NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework de interface multiplataforma para HMI de controlo industrial, painéis de monitorização e aplicações de escritório assentes em tecnologias de informação nacionais: oferece, em modo totalmente gerido, árvore de interface, layout, estilos e encaminhamento de entrada, com pontes nativas como primeira opção e desenho próprio como alternativa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Biblioteca de compreensão visual para .NET: transforma píxeis em texto, códigos de barras, objetos e rostos pesquisáveis e úteis para a tomada de decisões, com motores de reconhecimento substituíveis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Biblioteca de aprendizagem automática para .NET dedicada a dados tabulares e em fluxo: em quatro passos — obter os dados, treinar, guardar e prever — transforma tabelas de negócio em modelos prontos a implementar, e reaproveita resultados de treino externos através do ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Indústria e Internet das Coisas** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Biblioteca padrão da Internet das Coisas: define interfaces de driver, modelos de dispositivos (thing models) e contratos de transporte uniformes, desacopla as plataformas IoT dos drivers de hardware e fornece drivers genéricos para porta série, TCP, HTTP e outros meios. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Biblioteca do protocolo industrial Modbus: disponibiliza mestre e escravo, abrange 19 códigos de função e os transportes TCP/UDP/RTU/ASCII e suporta aquisição em lote com agregação de endereços contíguos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Biblioteca do protocolo Siemens S7: acede de forma totalmente gerida às séries S7-200 a S7-1500 e a outras, permite ler e escrever nas áreas DB e de entradas/saídas, inclui um simulador de PLC e pode ser utilizada como driver normalizado de IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca de protocolos para PLC Omron: abrange modelos com ligação em rede e por porta série através de FINS/TCP, FINS/UDP e HostLink, e realiza leitura e escrita de áreas de memória e monitorização de dispositivos sem dependências de terceiros. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Biblioteca de comunicação para PLC Mitsubishi: cobre as séries FX, Q, iQ-R e outras através de FxLinks por porta série e de frames Ethernet MC e SLMP, é totalmente gerida e não depende de bibliotecas comerciais licenciadas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver de comunicação para PLC Schneider: interpreta endereços nativos como %MW, %M, %I e %QW sobre Modbus TCP e oculta os detalhes do protocolo através de leitura e escrita por etiquetas e de conversão automática de tipos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Drivers dos protocolos OPC UA e OPC DA: unificam os dois tipos de servidores OPC numa interface de leitura e escrita de pontos IoT, devolvem resultados com código de qualidade e marca temporal e destinam-se ao controlo de processos e à aquisição de dados na indústria transformadora. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pilha do protocolo BACnet/IP para automação de edifícios: implementada de forma totalmente gerida, disponibiliza descoberta de dispositivos, leitura e escrita de propriedades, subscrição de alterações COV e tratamento de alarmes, com cliente e servidor, podendo servir como driver de plataformas IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pilha completa de servidor de rede e de aplicação LoRaWAN: implementada em C# puro, liga gateways Semtech e realiza a adesão à rede por OTAA/ABP, o agendamento de downlinks em Class A/C e a persistência de dados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plataforma de Internet das Coisas e gateway de edge leve: na interface southbound, recolhe dados dos dispositivos com drivers NewLife.IoT; na interface northbound, reporta dados e envia comandos por HTTP/MQTT; pode servir de esqueleto para plataformas personalizadas. | — |
| **Telemática veicular** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Cadeia completa do protocolo JT/T 808 de localização e monitorização de veículos: abrange as três versões de 2011, 2013 e 2019 e mais de 70 corpos de mensagem, com gateway TCP, administração Web e serviços de consumo de dados associados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocolo de interligação de plataformas JT/T 809: fornece cliente e servidor para plataformas de supervisão de transportes de nível superior e inferior, suporta cifragem da ligação e abrange as mensagens de serviço das três versões de 2011, 2013 e 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de vídeo a bordo JT/T 1078: analisa RTP e reencapsula em FLV/fMP4, oferece acesso TCP/UDP, transmissão em direto por HTTP/WebSocket e reprodução de gravações. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componentes de domínio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Biblioteca de documentos de escritório de código aberto para .NET: lê e escreve Excel, Word, PPT, PDF e outros formatos de forma unificada e sem dependências externas, e fornece snapshots estruturais e patches por âncoras para edição com IA. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Biblioteca de processamento de áudio multiplataforma para .NET: prioriza uma implementação totalmente gerida de codificação e descodificação, DSP, pré-processamento de voz e leitura e escrita de contentores, com uma cadeia de sinal livremente combinável. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Biblioteca de vídeo .NET para monitorização IoT e streaming em tempo real: organiza codificação e descodificação, contentores e publicação de fluxos através de uma API ao nível do frame, cobrindo cenários de vídeo como ONVIF e GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Unifica serviços de mapas como Baidu, AMap, Tencent e Tianditu através de uma única interface IMap, com conversão mútua de coordenadas e proteção por disjuntor para várias chaves integradas; mudar de fornecedor não exige alterar o código de negócio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Biblioteca de localização geográfica de IPv4 para servidores: em modo offline, usa pesquisa binária em memória mapeada para evitar carregar a tabela inteira; a opção online usa cache e os ficheiros de dados são atualizados automaticamente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Biblioteca offline de feriados chineses para assiduidade, escalas e faturação: integra os feriados e os dias de trabalho compensatório de vários anos, permite calcular anos futuros e inclui ainda o calendário lunar e os 24 termos solares. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Ferramentas e produtos** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caixa de ferramentas offline multiplataforma para programadores e operações de TI: integra geração de código, depuração de redes e equipamentos industriais, cifragem e decifragem, expressões regulares e processamento de texto, entre outras capacidades de uso corrente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Biblioteca de controlo da ordem de execução de testes xUnit: permite executar segundo a ordem do código-fonte ou definir prioridades com o atributo TestOrder, para que os casos de teste com dependências de ordem sejam executados como esperado. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host de servidores proxy: aloja simultaneamente no mesmo processo o encaminhamento de portas NAT e os proxies HTTP diretos e reversos, pode ser instalado como serviço do sistema e suporta atualização a quente da configuração e NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plataforma Git auto-hospedada pronta a usar: suporta repositórios públicos e privados e permissões de dois níveis, de equipa e pessoal, e inclui navegação de código, revisão Blame e auditoria de operações. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instalador do runtime .NET que pode ser executado a partir de um host mais antigo: seleciona automaticamente a versão LTS/STS adequada ao sistema e instala-a silenciosamente, abrangendo versões antigas do Windows e do Linux. | — |

> Os emblemas correspondem ao pacote NuGet principal de cada projeto; no OPC, são apresentados lado a lado os dois pacotes, UA e DA. Outros pacotes de temas, extensões e satélites encontram-se nas respetivas páginas do NuGet. Os restantes componentes não incluídos na tabela (extensões do Office, vários drivers de protocolo, temas e outros) estão disponíveis na [organização NewLifeX](https://github.com/NewLifeX) e em [newlifex.com](https://newlifex.com).

## Equipe

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

A equipa NewLife foi fundada em 2002 e dedica-se há mais de duas décadas ao ecossistema tecnológico de .NET, Internet das Coisas (IoT) e IA. Lidera perto de uma centena de projetos de código aberto, dos quais 48 são projetos principais incluídos no mapa do ecossistema, e tem como lema «não há primeiro nem último na aprendizagem — o domínio conquista o respeito».

Os projetos de código aberto abrangem energia, logística e entrega de encomendas, saúde, eletrónica automóvel, controlo industrial, educação, comércio eletrónico transfronteiriço, gestão empresarial, Internet, big data e tecnologias de informação de origem nacional, para os quais oferecem soluções integradas de software e hardware.

Os componentes de código aberto já foram descarregados <!--nuget-total:start-->6.97M<!--nuget-total:end--> vezes do NuGet (dados de todo o ecossistema, até dezembro de 2026).

Site oficial: https://newlifex.com · Organização de código aberto: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Conta oficial no WeChat: 智能大石头 (escaneie para seguir)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licença
MIT; mantenha o aviso de copyright e você poderá usá-lo livremente em projetos comerciais / open source.

---

