<!-- generated from README.md by tools/sync-readme-package.ps1; do not edit -->

# NewLife.Map - Unified Map Component Library

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/NewLife.Map?logo=github)
![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.Map?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.Map?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.Map?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.Map?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.Map/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.Map/actions/workflows/test.yml)
[![locales](https://img.shields.io/badge/locales-11-2ea44f?logo=dotnet)](https://github.com/NewLifeX/NewLife.Map/blob/master/Doc/多语言本地化.md)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.Map?logo=github)](https://github.com/NewLifeX/NewLife.Map/graphs/contributors)

<!-- lang:start -->
🌐 [简体中文](https://github.com/NewLifeX/NewLife.Map/blob/master/README.zh-CN.md) | [繁體中文](https://github.com/NewLifeX/NewLife.Map/blob/master/README.zh-TW.md) | [Español](https://github.com/NewLifeX/NewLife.Map/blob/master/README.es.md) | [Deutsch](https://github.com/NewLifeX/NewLife.Map/blob/master/README.de.md) | [日本語](https://github.com/NewLifeX/NewLife.Map/blob/master/README.ja.md) | [Français](https://github.com/NewLifeX/NewLife.Map/blob/master/README.fr.md) | [Português](https://github.com/NewLifeX/NewLife.Map/blob/master/README.pt.md) | [Русский](https://github.com/NewLifeX/NewLife.Map/blob/master/README.ru.md) | [한국어](https://github.com/NewLifeX/NewLife.Map/blob/master/README.ko.md) | [العربية](https://github.com/NewLifeX/NewLife.Map/blob/master/README.ar.md)
<!-- lang:end -->

A map component library that unifies Baidu, AMap, Tencent, Tianditu and the enterprise map API platform behind a single interface. It hides vendor differences and provides geocoding, reverse geocoding, distance calculation, coordinate conversion and multi-key circuit breaking.  

Source: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## Repository layout
| Project | Role | Description |
| ---- | ---- | ---- |
| `NewLife.Map` | Map component library (NuGet package) | Unified `IMap` interface + multi-vendor adapters + coordinate conversion + key circuit breaking |
| `MapApi` | Enterprise map API platform (web service) | Multi-vendor aggregation + multi-level GeoHash cache + Cube admin backend |
| `XUnitTest` | Unit tests | Geocoding / reverse geocoding / distance / coordinate conversion tests for each provider (real-service integration cases are skipped by default) |

## Documentation
- [Requirements](https://github.com/NewLifeX/NewLife.Map/blob/master/Doc/需求文档.md) — vision, core goals, functional requirements, deferred list
- [Feature list](https://github.com/NewLifeX/NewLife.Map/blob/master/Doc/功能清单.md) — module/feature codes with three-dimensional status tracking (implementation/test/comments)
- [Architecture](https://github.com/NewLifeX/NewLife.Map/blob/master/Doc/架构设计.md) — layering, components, key flows and design decisions
- [Competitive analysis](https://github.com/NewLifeX/NewLife.Map/blob/master/Doc/竞品分析.md) — comparison matrix and gap analysis versus Geocoding.net / ProjNET / domestic single-vendor wrappers

## Features
- Unified `IMap` interface that hides the differences between Baidu / AMap / Tencent / Tianditu / enterprise self-hosted (NewLifeMap); switching vendors requires zero code changes
- Geocoding (address → coordinates) / reverse geocoding (coordinates → address), automatically merging POI semantic information to complete address components
- Route distance / driving time, with vendor-specific strategy parameters abstracted away
- Administrative division queries (AMap / Tencent), POI / region search (Baidu / Tianditu), IP location (Baidu / Tencent / platform online resolution)
- Coordinate system conversion: built-in offline formulas for WGS84 / GCJ02 / BD09 + vendor online batch conversion (Baidu's special from/to mapping is encapsulated)
- Multi-key rotation with automatic circuit breaking + scheduled recovery; a single key being rate-limited or banned does not affect overall availability
- Token-bucket rate limiting via `MaxQps` and request statistics (total / success rate / average latency), preventing a single key from being banned by high-frequency requests
- Optional exception throwing via `ThrowException`, making unified handling easier for upper layers
- Multiple target frameworks: net45 / net461 / netstandard2.0 / netstandard2.1 (compatible with legacy projects and modern .NET)
- Strong-name signed, suitable for reflection and plugin systems
- Built-in runtime localization: 11 languages with English as the source and fallback; exception messages, logs and assembly metadata are translated through compile-time locale tables
- Stardust registry integration: the `NewLifeMap` provider discovers server addresses automatically, enabling seamless switching across multiple instances / blue-green deployments

## Installation
```bash
# Stable
dotnet add package NewLife.Map
# Preview (date-based)
dotnet add package NewLife.Map --prerelease
```

## Quick start
```csharp
using NewLife.Map;
using NewLife.Data;

// Choose a concrete map provider (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // Separate multiple keys with commas

// 1. Forward geocoding: address -> coordinates
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. Reverse geocoding: coordinates -> address
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. Distance (driving)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. Coordinate conversion (offline formulas)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> Coordinates must use spherical coordinates (longitude/latitude); the output is a point in the BD09 coordinate system.

## Create dynamically through the factory
```csharp
var m1 = Map.Create("Baidu");           // Automatically matches the *Map suffix
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// Or create by enum
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` is set after instantiation; multiple keys are separated by commas and rotated internally.

## Map providers
| Provider | Class | Main capabilities | Notes |
| ------ | ---- | -------- | ---- |
| Baidu Maps | `BaiduMap` | Geocoding / reverse geocoding / distance / POI search / IP location / coordinate conversion (online + offline) | `KeyName=ak` |
| AMap | `AMap` | Geocoding / reverse geocoding / distance / administrative divisions | `KeyName=key` |
| Tencent Maps | `WeMap` | Geocoding / reverse geocoding / distance / IP location / administrative divisions | `KeyName=key` |
| Tianditu | `TianDiTu` | Geocoding / reverse geocoding / distance (with waypoints) / POI search | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | Geocoding / reverse geocoding (open source, free, no key, WGS84) | No key required |
| NewLife Map Platform | `NewLifeMap` | Enterprise aggregation API (connects to the MapApi platform) | Service discovery via Stardust |

> To add a provider, see "Steps to extend a new map provider" below and follow the AMap/BaiduMap pattern.

## Coordinate system conversion
| Name | Description | Common vendors |
| ---- | -------- | ---- |
| WGS84 | International GPS standard | Raw device positioning |
| GCJ02 | Offset applied by the State Bureau of Surveying and Mapping | AMap / Tencent / most Chinese online maps |
| BD09 | Baidu offset | Baidu |

```csharp
// Offline formula conversion, no vendor quota consumed
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Baidu online batch conversion, from/to index values already encapsulated
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## AppKey multi-key rotation and circuit breaking
- Pass `AppKey="k1,k2,k3"`; each request increments an index and takes the remainder for rotation
- When a response matches invalid keywords (such as `TOO_FREQUENT` / `LIMIT` / `INVALID`), `RemoveKey()` is called to take that key offline temporarily
- Offline keys enter `_pendingKeys` and are scanned by a `TimerX` timer, then restored automatically when due
- Recovery time policy: currently passed in by the caller (for example, 1 hour)

## NewLifeMap aggregation platform
`NewLifeMap` points to the built-in `MapApi` enterprise map API platform. The platform aggregates multiple vendors and caches results, so clients do not need to be aware of the underlying differences.

```csharp
// Option 1: specify the server directly
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// Option 2: dependency injection + Stardust Registry automatic address resolution
services.AddSingleton<IMap, NewLifeMap>();
// The NewLifeMap(IServiceProvider) constructor tries: IRegistry -> StarFactory
```

- The bound `ApiHttpClient` automatically updates the server address list, enabling seamless switching during MapApi multi-replica / blue-green deployments
- The platform exposes unified `GET /Map/Geo`, `/Map/ReverseGeo` (reverse geocoding), `/Map/GeoAddress` (forward geocoding) and `/Map/Distance` (distance) endpoints; a four-level GeoHash cache (6–9 characters) reduces vendor calls

## Error handling
- Default: a non-success response does not throw; the method returns `null`
- With `map.ThrowException = true;`, an `Exception` is thrown for unified capture in the outer layer
- Debug information for the most recent request: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## API overview
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
Extensions (provider-specific):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // BaiduMap / TianDiTu POI / region search
Task<IList<GeoArea>> GetAreaAsync(...);       // AMap administrative divisions
Task<IDictionary<string, object?>> IpLocationAsync(...); // BaiduMap / WeMap IP location
```

## Extending a new map provider
1. Create a class `XXXMap : Map, IMap`
2. Set `Server` / `KeyName`
3. Override `InvokeAsync<T>` to parse the vendor's unified response structure & error codes
4. Implement `GetGeoAsync` / `GetReverseGeoAsync` / other required capabilities
5. If there are vendor-specific rate-limiting / invalidation signals, override `IsValidKey` to return true and trigger temporary offline
6. Register in the `MapFactory` static constructor with `Register<XXXMap>(MapKinds.XXX)`
7. Submit unit tests covering the main functionality and edge cases

## Unit tests
The repository contains the `XUnitTest` project; the solution is `NewLife.Map.slnx` (VS 2026 / .NET 10 new XML format):
- By default it runs **deterministic tests**: 84 cases; a local HTTP stub service covers URL construction and response parsing for each vendor; execution takes about 0.4–1 second and runs reliably on all RIDs (including CI)
- Real vendor / OSM / platform online tests are marked `Category=Integration` and **skipped by default** via `IntegrationFact`; "Run All" in the VS Test Explorer behaves the same as `dotnet test`
- To enable integration tests: first set the environment variable `NEWLIFE_MAP_INTEGRATION=1`, then run with `--filter "Category=Integration"`
- Keep real keys in local user secrets or environment variables; never commit them to the repository

Run (Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # Optional: live-environment integration
```

## Build
```bash
dotnet build -c Release
```
The output (multi-framework build) is located in `Bin/`.

## Compatibility testing (CI)
Triggered on push / PR, covering mainstream RIDs:
- Unit test matrix: win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch, QEMU emulation + Loongson .NET SDK, see `test.yml`)
- NativeAOT smoke matrix: the same four RIDs (`AotSmoke` project, 19 scenarios), see `aot.yml`

## Roadmap / TODO
> All completed on 2026-08-04: concurrent rate limiting (MAP-12), failure metrics (MAP-13), benchmark comparison (MAP-14)

## Versioning
Major version = compatibility changes; minor version = new features; revision = fixes / optimizations. `VersionSuffix` carries a date for easy build identification.

## Contributing
Issues / PRs are welcome: bugs, performance optimizations, support for more maps, documentation and tests. Before submitting, please read `.github/copilot-instructions.md` to keep the code style consistent.

## Ecosystem Map

The NewLife ecosystem is layered by dependency, and each project is versioned and released independently. The map below is identical, word for word, in every NewLife repository; each project links to its code repository and its corresponding NuGet package.

| Project | What it does | Downloads |
| --- | --- | --- |
| **Foundation** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Core foundation of the NewLife ecosystem: logging, configuration, caching, networking, serialization, scheduling, and APM tracing in one library, built for high performance and low allocations. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | High-performance .NET data middleware: multi-level caching, automatic sharding and partitioning, and strongly typed queries handle single tables with tens of billions of rows, across dozens of databases. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | High-performance .NET networking library with TCP/UDP and SRMP support, measured at 1.77M pps and 4M long-lived connections on a single machine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Unified .NET remote communication framework: SRMP, HTTP, and WebSocket carry RPC, streaming push, device command dispatch, and automatic updates. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Cross-platform service framework for long-running .NET applications: install your program as a system service and get start/stop, monitoring, restart, and self-healing in one place. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | `dotnet new` template set for NewLife projects, covering admin dashboards, WebApi, data layers, background jobs, system daemons, and network services. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data Storage & Messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | High-performance .NET Redis client with microsecond latency, built-in connection pooling and message queues, and support for Alibaba Cloud, Tencent Cloud, and Huawei Cloud Redis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Pure managed .NET RocketMQ client supporting both Remoting and gRPC, with zero third-party dependencies and compatibility with Apache RocketMQ and several cloud message queues. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT implementation with zero third-party dependencies: one package provides both client and broker, covers 3.1 through 5.0, and includes clustering, bridging, and a rules engine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pure C# hybrid database that runs embedded or networked: one engine combines relational, time-series, message-queue, and key-value storage, and backup or migration is as simple as copying a folder. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pure C# MySQL ADO.NET driver with zero third-party dependencies: pipelined batch writes and end-to-end async boost throughput, and it supports XCode and EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pure C# TDengine ADO.NET driver that selects REST, WebSocket, or native RPC by address; the first two need no native library on the machine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pure C# ADO.NET driver with zero third-party dependencies: one package works with PrestoDB and Trino, is optimized for XCode first, and supports read-only EF Core and EF6. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Distributed** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Rapid admin-backend infrastructure for .NET: define an entity and get a management console with user permissions and standard APIs, plus built-in SSO, an OAuth server, and multi-tenancy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube's Vue 3 + Element Plus front-end skin: once the backend defines controllers and field metadata, you get working CRUD pages, with partial overrides and micro-frontend assembly. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube's React 19 + Ant Design 6 front-end skin: list and form pages are generated from backend field metadata, and adding the package alongside NewLife.Cube delivers a complete admin console. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Brings service discovery, configuration, monitoring, deployment, and gateways for distributed applications into one platform; applications join with two lines of code and nodes with one agent. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Pure .NET distributed task scheduling and real-time data computation platform: large jobs split into parallel shards, failures retry automatically, and the business side only writes a Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, UI & Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Open-source AI foundation for .NET: a unified IChatClient interface connects to 47 model providers and offers function calling, MCP, multimodal, and multi-agent capabilities. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Open-source standard web chat system and AI gateway built on NewLife.AI: multi-model chat, skills, and usage management, deployable standalone or embeddable in ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Pure managed .NET imaging foundation: multi-format encoding and decoding, pixel processing, and 2D rendering without system graphics components, with NativeAOT support. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Cross-platform UI framework for industrial HMI, monitoring dashboards, and Xinchuang (domestic IT) office systems: pure managed UI trees, layout, styling, and input routing, preferring native bridges with self-drawing as fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Vision understanding library for .NET: turns pixels into searchable, decision-ready text, barcode, object, and face results, with swappable recognition engines. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Tabular and streaming-data machine learning for .NET: load, train, save, and predict turn business tables into deployable models, while ONNX lets you reuse externally trained models. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrial & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT standard library: unified driver interfaces, thing models, and transport contracts decouple IoT platforms from hardware drivers, and common serial, TCP, and HTTP drivers are included. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Industrial Modbus protocol library with both master and slave, covering 19 function codes and TCP/UDP/RTU/ASCII transports, and merging contiguous addresses into batch reads. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens S7 protocol library: pure managed access to S7-200 through S7-1500, DB and I/O area read/write, a built-in PLC simulator, and it works as a standard IoT driver. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron PLC protocol library: FINS/TCP, FINS/UDP, and HostLink cover Ethernet and serial models, with zero-dependency memory-area read/write and device monitoring. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi PLC communication library: serial FxLinks plus MC and SLMP Ethernet frames cover FX, Q, and iQ-R series; pure managed with no commercial licensed library required. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Schneider PLC communication driver: uses Modbus TCP to resolve native addresses such as %MW, %M, %I, and %QW, hiding protocol details behind tag-style reads and writes and automatic type conversion. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA and OPC DA protocol driver: unifies both kinds of OPC servers behind the IoT point read/write interface, returning values with quality codes and timestamps for process control and manufacturing data acquisition. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP building-automation protocol stack: pure managed device discovery, property read/write, COV change subscriptions, and alarm handling, with both client and server roles and usable as an IoT platform driver. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Full LoRaWAN network and application server stack in pure C#: connects Semtech gateways and handles OTAA/ABP joining, Class A/C downlink scheduling, and data persistence. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lightweight IoT platform and edge gateway: collects device data southbound through NewLife.IoT drivers, reports and receives control northbound over HTTP/MQTT, and works as a scaffold for custom platforms. | — |
| **Vehicle Telematics** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | End-to-end JT/T 808 vehicle positioning and monitoring: covers the 2011, 2013, and 2019 protocol versions with 70+ message bodies, plus a TCP gateway, web management, and consumer services. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 platform-to-platform interconnect protocol: client and server for upper- and lower-level transport regulators, link encryption, and business messages from the 2011, 2013, and 2019 versions. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 in-vehicle video protocol: parses RTP and remuxes to FLV/fMP4, with TCP and UDP ingestion, HTTP/WebSocket live streaming, and recorded video playback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domain Components** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Open-source office document library for .NET with zero external dependencies: reads and writes Excel, Word, PPT, PDF, and more, and offers structural snapshots and anchor patches for AI editing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Cross-platform audio processing library for .NET: pure managed implementations where possible for codecs, DSP, speech preprocessing, and container I/O, with freely composable signal chains. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | A .NET video library for IoT surveillance and real-time streaming: frame-level APIs organize codecs, containers, and stream publishing, covering ONVIF, GB/T 28181, and other video scenarios. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | One IMap interface unifies Baidu, AMap, Tencent, Tianditu, and other geographic services, with coordinate conversion and multi-key circuit breaking built in, so switching providers needs no code changes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Server-side IPv4 geolocation library: offline lookups use memory-mapped binary search to avoid loading the whole table, online lookup is optional and cached, and data files update automatically. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Offline Chinese holiday library for attendance, scheduling, and billing: built-in holiday and adjusted-workday data for past years, projections for future years, plus the lunar calendar and 24 solar terms. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Tools & Products** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cross-platform offline toolbox for developers and operators: code generation, network and industrial device debugging, encryption, regular expressions, text processing, and other everyday tools. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit test ordering library: run tests in source order or assign priority with the TestOrder attribute, so cases with dependencies execute as intended. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Proxy server host: NAT port forwarding plus HTTP forward and reverse proxying in one process, installable as a system service, with hot configuration reload and NativeAOT support. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Self-hosted Git platform out of the box: public and private repositories, team and personal permission levels, code browsing, Blame review, and operation auditing. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | .NET runtime installer that can start from an older host: automatically selects LTS/STS by OS and installs silently, covering older Windows and Linux. | — |

> Badges show each project's primary NuGet package; for OPC, the UA and DA packages are shown side by side. Other theme, extension, and satellite packages are on their NuGet pages. Additional components not listed here (Office extensions, protocol drivers, skins, and more) are available under the [NewLifeX organization](https://github.com/NewLifeX) and on [newlifex.com](https://newlifex.com).

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Founded in 2002, the NewLife team has spent more than two decades focused on the .NET, IoT, and AI technology ecosystem, leads nearly 100 open-source projects (48 of them core projects in this map), and lives by the motto "learning has no seniority — mastery earns respect".

Its open-source projects span power, logistics and express delivery, healthcare, automotive electronics, industrial control, education, cross-border e-commerce, enterprise management, internet, big data, and Xinchuang (domestic IT innovation), providing integrated software and hardware solutions for these industries.

Open-source components have been downloaded <!--nuget-total:start-->6.97M<!--nuget-total:end--> times from NuGet (ecosystem-wide, as of 2026-12).

Website: https://newlifex.com · Open source organization: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat Official Account: 智能大石头 (scan to follow)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## License
MIT; keep the copyright notice and you are free to use it in commercial / open-source projects.

---
