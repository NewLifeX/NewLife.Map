# NewLife.Map - 统一地图组件库

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/NewLife.Map?logo=github)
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
🌐 [English](README.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

统一封装百度、高德、腾讯、天地图与企业地图接口平台的地图组件库，以一套接口屏蔽各家差异，提供地理编码、逆地理编码、距离计算、坐标转换与多 Key 熔断能力。  

源码： https://github.com/NewLifeX/NewLife.Map  
Nuget：`NewLife.Map`  

> ℹ️ 本中文版与 [English README](README.md) 同批维护；若两者内容不一致，以英文版为对外口径。

## 仓库组成
| 工程 | 定位 | 说明 |
| ---- | ---- | ---- |
| `NewLife.Map` | 地图组件库（NuGet 包） | 统一接口 `IMap` + 多厂商适配 + 坐标转换 + Key 熔断 |
| `MapApi` | 企业地图接口平台（Web 服务） | 聚合多厂商 + GeoHash 多级缓存 + 魔方后台管理 |
| `XUnitTest` | 单元测试 | 各提供者地理编码 / 逆地理 / 距离 / 坐标转换测试（真实服务集成用例默认跳过） |

## 文档
- [需求文档](Doc/需求文档.md) — 愿景、核心目标、功能需求、暂缓清单
- [功能清单](Doc/功能清单.md) — 模块/功能编码与实现/测试/注释三维状态追踪
- [架构设计](Doc/架构设计.md) — 分层、组件、关键流程与设计决策
- [竞品分析](Doc/竞品分析.md) — 与 Geocoding.net / ProjNET / 国产单厂商封装等对比矩阵与差距分析

## 功能特性
- 统一接口 `IMap`，屏蔽百度 / 高德 / 腾讯 / 天地图 / 企业自建（NewLifeMap）差异，切换厂商零改动
- 地理编码（地址→坐标）/ 逆地理编码（坐标→地址），自动融合 POI 语义信息补全地址组件
- 路径距离 / 驾车时间，不同厂商策略参数差异已抽象
- 行政区划查询（高德 / 腾讯）、POI / 区域检索（百度 / 天地图）、IP 定位（百度 / 腾讯 / 平台在线解析）
- 坐标系互转：WGS84 / GCJ02 / BD09 内置离线公式 + 厂商在线批量转换（百度特殊 from/to 映射已封装）
- 多 Key 轮询与自动熔断 + 定时恢复，单个 Key 超限 / 封禁不影响整体可用
- 令牌桶限速 `MaxQps` 与请求统计（总数 / 成功率 / 平均耗时），避免单 Key 高频请求被封禁
- 可选抛出异常 `ThrowException`，便于上层统一处理
- 多目标框架：net45 / net461 / netstandard2.0 / netstandard2.1（兼容老项目与现代 .NET）
- 强命名签名，适合反射与插件体系
- 内置运行时多语言：11 种语言，英文为源文与兜底；异常消息、日志与程序集元数据经编译期词表按当前语言翻译
- 星尘注册中心集成：`NewLifeMap` 提供者自动发现服务端地址，多实例 / 蓝绿发布无感切换

## 安装
```bash
# 稳定版
 dotnet add package NewLife.Map
# 预览版（带日期）
 dotnet add package NewLife.Map --prerelease
```

## 快速开始
```csharp
using NewLife.Map;
using NewLife.Data;

// 选择一个具体地图提供者（BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap）
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // 多个 key 用逗号分隔

// 1. 正向地理编码：地址 -> 坐标
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  语义:{geo?.Title}");

// 2. 逆地理编码：坐标 -> 地址
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. 距离（驾车）
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. 坐标转换（离线公式）
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> 坐标系需使用球面坐标（经纬度），输出为 BD09 坐标系的点。

## 通过工厂动态创建
```csharp
var m1 = Map.Create("Baidu");           // 自动匹配 *Map 后缀
var m2 = Map.Create("AMap");            // 高德
var m3 = Map.Create("NewLifeMap");

// 或按枚举创建
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` 在实例化后设置；多个 key 以逗号分隔，内部轮询使用。

## 地图提供者
| 提供者 | 类名 | 主要能力 | 备注 |
| ------ | ---- | -------- | ---- |
| 百度地图 | `BaiduMap` | 地理/逆地理/距离/POI检索/IP定位/坐标转换(在线+离线) | `KeyName=ak` |
| 高德地图 | `AMap` | 地理/逆地理/距离/行政区划 | `KeyName=key` |
| 腾讯地图 | `WeMap` | 地理/逆地理/距离/IP定位/行政区划 | `KeyName=key` |
| 天地图 | `TianDiTu` | 地理/逆地理/距离(含途经点)/POI检索 | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | 地理/逆地理（开源免费无 Key，WGS84） | 无需 Key |
| 新生命地图平台 | `NewLifeMap` | 企业聚合接口（对接 MapApi 平台） | 通过 Stardust 服务发现 |

> 新增提供者请参考下文「扩展一个新地图提供者步骤」，按 AMap/BaiduMap 模式实现。

## 坐标系转换
| 名称 | 说明 | 常见厂商 |
| ---- | ---- | -------- |
| WGS84 | 国际通用 GPS | 设备原始定位 |
| GCJ02 | 国测局加偏 | 高德 / 腾讯 / 绝大多数国内在线地图 |
| BD09 | 百度加偏 | 百度 |

```csharp
// 离线公式转换，不消耗厂商配额
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// 百度在线批量转换，from/to 索引值已封装
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## AppKey 多 Key 轮询与熔断
- 传入 `AppKey="k1,k2,k3"`，每次请求递增索引取余轮询
- 响应命中无效关键字（如 `TOO_FREQUENT` / `LIMIT` / `INVALID` 等）时调用 `RemoveKey()` 暂时下线
- 下线 Key 进入 `_pendingKeys`，由 `TimerX` 定时扫描，到期自动恢复
- 恢复时间策略：当前实现为调用处自行传入（例如 1 小时）

## NewLifeMap 聚合平台
`NewLifeMap` 指向仓库内置的 `MapApi` 企业地图接口平台，平台侧聚合多家厂商并缓存结果，客户端无需感知底层差异。

```csharp
// 方式1：直接指定服务端
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// 方式2：依赖注入 + Stardust Registry 自动解析地址
services.AddSingleton<IMap, NewLifeMap>();
// NewLifeMap(IServiceProvider) 构造函数中会尝试：IRegistry -> StarFactory
```

- 绑定的 `ApiHttpClient` 会自动更新服务端地址列表，MapApi 多副本 / 蓝绿发布时无感切换
- 平台侧提供 `GET /Map/Geo`、`/Map/ReverseGeo`（逆地理）、`/Map/GeoAddress`（正向地理）、`/Map/Distance`（距离）统一接口，GeoHash 6~9 位四级缓存降低厂商调用量

## 错误处理
- 默认：接口返回非成功状态不抛异常，方法返回 `null`
- 设置 `map.ThrowException = true;` 后抛出 `Exception`，便于外层统一捕获
- 最近一次请求调试信息：`LastUrl` / `LastString` / `LastResult` / `LastKey`

## 常用 API 一览
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
扩展（部分提供者特有）：
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // BaiduMap / TianDiTu POI / 区域检索
Task<IList<GeoArea>> GetAreaAsync(...);       // AMap 行政区划
Task<IDictionary<string, object?>> IpLocationAsync(...); // BaiduMap / WeMap IP 定位
```

## 扩展一个新地图提供者
1. 新建类 `XXXMap : Map, IMap`
2. 设置 `Server` / `KeyName`
3. 重写 `InvokeAsync<T>` 解析该厂商统一返回结构 & 错误码
4. 实现 `GetGeoAsync` / `GetReverseGeoAsync` / 其它所需能力
5. 若有专属限流/失效特征，重写 `IsValidKey` 返回 true 触发临时下线
6. 在 `MapFactory` 静态构造中 `Register<XXXMap>(MapKinds.XXX)` 注册
7. 提交单元测试覆盖主要功能与边界

## 单元测试
仓库包含 `XUnitTest` 工程，解决方案为 `NewLife.Map.slnx`（VS 2026 / .NET 10 新版 XML 格式）：
- 默认运行**确定性测试**：84 个用例，本地 HTTP 桩服务覆盖各厂商 URL 构造与响应解析，测试执行约 0.4~1 秒，可在全部 RID（含 CI）稳定执行
- 真实厂商 / OSM / 平台在线测试标记 `Category=Integration`，并由 `IntegrationFact` **默认跳过**；VS 测试资源管理器「全部运行」与 `dotnet test` 行为一致
- 启用集成测试：先设置环境变量 `NEWLIFE_MAP_INTEGRATION=1`，再以 `--filter "Category=Integration"` 运行
- 请将真实 Key 放入本地用户机密或环境变量，不要提交到仓库

运行（Windows PowerShell）：
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # 可选：真实环境联调
```

## 构建
```bash
dotnet build -c Release
```
输出（多框架编译）位于 `Bin/`。

## 兼容性测试（CI）
push / PR 触发，覆盖主流 RID：
- 单元测试矩阵：win-x64 / linux-x64 / linux-arm64 / linux-la64（龙芯，QEMU 仿真 + 龙芯 .NET SDK，见 `test.yml`）
- NativeAOT 冒烟矩阵：同上四个 RID（`AotSmoke` 工程，19 个场景），见 `aot.yml`

## Roadmap / TODO
> 2026-08-04 已全部完成：并发限速（MAP-12）、故障统计 Metrics（MAP-13）、Benchmark 基准对比（MAP-14）

## 版本策略
主版本 = 兼容性变更；次版本 = 新功能；修订号 = 修复 / 优化。`VersionSuffix` 带日期，便于快速定位构建。

## 贡献
欢迎 Issue / PR：Bug、性能优化、支持更多地图、补充文档与测试。提交前请阅读 `.github/copilot-instructions.md` 以保持代码风格一致。

## 生态版图

NewLife 生态按依赖分层，各项目独立版本、独立发版。下面的版图在所有 NewLife 仓库中逐字一致；每个项目链接到代码仓库与对应的 NuGet 包。

| 项目 | 一句话定位 | 下载量 |
| --- | --- | --- |
| **基础底座** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | NewLife 生态的基础核心库：统一提供日志、配置、缓存、网络、序列化、定时调度与 APM 追踪，兼顾高性能与低分配。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 高性能 .NET 数据中间件：以多级缓存、自动分表分库与强类型查询支撑百亿级单表，兼容数十种数据库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 高性能 .NET 网络通信库，支持 TCP/UDP 与 SRMP 协议，单机实测 177 万 pps、400 万长连接。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 统一的 .NET 远程通信框架：以 SRMP、HTTP 与 WebSocket 承载 RPC、流式推送、设备指令下发与自动更新。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 面向长期运行 .NET 应用的跨平台服务框架：把程序安装为系统服务，统一提供启停、监控、重启与自愈。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | NewLife 项目的 dotnet new 模板集：覆盖管理后台、WebApi、数据层、后台任务、系统守护与网络服务。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **数据存储与消息** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 高性能 .NET Redis 客户端：微秒级延迟，内置连接池与消息队列，并适配阿里云、腾讯云和华为云 Redis。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 纯托管 .NET RocketMQ 客户端：支持 Remoting 与 gRPC 双协议接入，零第三方依赖，适配 Apache RocketMQ 与多家云消息队列。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 零第三方依赖的 MQTT 协议实现：同一包提供客户端与 Broker，覆盖 3.1 至 5.0，内置集群、桥接与规则引擎。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 纯 C# 混合数据库：嵌入与网络双模运行，一套引擎融合关系型、时序、消息队列与键值存储，拷贝文件夹即可备份迁移。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 纯 C#、零第三方依赖的 MySQL ADO.NET 驱动：以管道化批量写入和全链路异步提升吞吐，支持 XCode 与 EF。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 纯 C# TDengine ADO.NET 驱动：按地址自动选择 REST、WebSocket 或原生 RPC，前两者无需本机动态库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 纯 C#、零第三方依赖的 ADO.NET 驱动：一个包兼容 PrestoDB 与 Trino，优先适配 XCode，并支持只读 EF Core/EF6。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web 与分布式** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | 面向 .NET 的后台快速开发基础设施：定义实体即得带用户权限与标准 API 的管理后台，内置 SSO、OAuth 服务端与多租户能力。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | 魔方 Vue 3 + Element Plus 前端皮肤：后端定义控制器与字段元数据后即得可用 CRUD 页面，支持局部覆盖与微前端装配。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | 魔方 React 19 + Ant Design 6 前端皮肤：按后端字段元数据生成列表与表单，与 NewLife.Cube 配合引包即可获得完整管理后台。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 把分布式应用的注册发现、配置、监控、发布与网关收进一个平台，应用加两行代码、节点装一个代理即可接入。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 纯 .NET 的分布式任务调度与实时数据计算平台：把大任务切成并行分片，失败自动重试，业务只需写一个 Handler。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI、界面与视觉** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 面向 .NET 的开源 AI 基础库：用统一 IChatClient 接口接入 47 家模型服务商，提供函数调用、MCP、多模态与多智能体能力。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | 基于 NewLife.AI 的开源标准 Web 对话系统与 AI 网关：提供多模型对话、技能与用量管理，可独立部署或嵌入 ASP.NET Core。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 纯托管的 .NET 图像基础库：无需系统图形组件即可完成多格式编解码、像素处理与 2D 渲染，并支持 NativeAOT。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 面向工控 HMI、监控面板与信创办公的跨平台界面框架：纯托管提供界面树、布局、样式与输入路由，原生桥接优先、自绘兜底。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | 面向 .NET 的视觉理解库：把像素变成可检索、可决策的文字、条码、目标与人脸结果，识别引擎可替换。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 面向 .NET 的表格与流水数据机器学习库：用取数、训练、保存、预测四步把业务表变成可部署模型，并通过 ONNX 复用外部训练成果。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **工业与物联网** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 物联网标准库：定义统一的驱动接口、物模型与传输契约，解耦 IoT 平台与硬件驱动，并提供串口、TCP、HTTP 等通用驱动。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 工业现场 Modbus 协议库：主从双端齐备，覆盖 19 个功能码与 TCP/UDP/RTU/ASCII 传输，支持连续地址合并批量采集。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 西门子 S7 协议库：纯托管访问 S7-200 至 S7-1500 等系列，支持 DB 与输入输出区读写，内置 PLC 模拟器并可作为 IoT 标准驱动。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 欧姆龙 PLC 协议库：以 FINS/TCP、FINS/UDP 与 HostLink 覆盖网口和串口机型，零第三方依赖实现存储区读写与设备监控。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 三菱 PLC 通信库：以串口 FxLinks 与 MC、SLMP 以太网帧覆盖 FX、Q、iQ-R 等系列，纯托管且不依赖商业授权库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 施耐德 PLC 通信驱动：基于 Modbus TCP 解析 %MW、%M、%I、%QW 等原生地址，以标签式读写和自动类型转换屏蔽协议细节。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA 与 OPC DA 协议驱动：把两类 OPC 服务器统一为 IoT 点位读写接口，返回带质量码与时间戳的结果，面向过程控制和制造业采集。 | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP 楼宇自控协议栈：纯托管实现设备发现、属性读写、COV 变更订阅与报警处理，客户端与服务端兼备，可作 IoT 平台驱动。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN 网络与应用服务器全栈：纯 C# 实现，接入 Semtech 网关并完成 OTAA/ABP 入网、Class A/C 下行调度与数据持久化。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 轻量级物联网平台与边缘网关：南向以 NewLife.IoT 驱动采集设备数据，北向经 HTTP/MQTT 上报并下发控制，可作自定义平台脚手架。 | — |
| **车联网** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 车辆定位与监控全链路：覆盖 2011/2013/2019 三版协议与 70+ 消息体，并配套 TCP 网关、Web 管理与消费服务。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 部标平台互联协议：提供上下级运输监管平台的客户端与服务端，支持链路加密，覆盖 2011/2013/2019 三版业务消息。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 车载视频协议：解析 RTP 并转封装为 FLV/fMP4，提供 TCP/UDP 接入、HTTP/WebSocket 直播与录像回放。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **领域组件** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | 面向 .NET 的开源办公文档库：以零外部依赖统一读写 Excel、Word、PPT、PDF 等格式，并面向 AI 编辑提供结构快照与锚点补丁。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | 面向 .NET 的跨平台音频处理库：以纯托管优先实现编解码、DSP、语音前处理与容器读写，信号链可自由组合。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | 面向物联网监控与实时流媒体的 .NET 视频库：以帧级 API 组织编解码、容器与推流，覆盖 ONVIF、GB/T 28181 等视频场景。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 用一套 IMap 接口统一百度、高德、腾讯、天地图等地理服务，内置坐标互转与多 Key 熔断，业务切换厂商无需改代码。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | 面向服务端的 IPv4 归属地库：离线以内存映射二分检索避免整表加载，在线可选并带缓存，数据文件自动更新。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 面向考勤、排班与计费的离线中国假期库：内置历年放假与调休安排，可推算未来年份，并附农历与二十四节气。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **工具与产品** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 面向开发者与运维的跨平台离线工具箱：集成代码生成、网络与工业设备调试、加解密、正则与文本处理等常用能力。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit 测试执行顺序控制库：支持按源码顺序执行，也可用 TestOrder 特性指定优先级，让有先后依赖的用例按预期运行。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | 代理服务器宿主：单进程同时托管 NAT 端口转发、HTTP 正向与反向代理，可装为系统服务，支持配置热更新和 NativeAOT。 | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 开箱即用的自托管 Git 平台：支持公有、私有仓库和团队、个人两级权限，内置代码浏览、Blame 审阅与操作审计。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 可从低版本宿主启动的 .NET 运行时安装器：按系统自动选择 LTS/STS 版本并静默安装，覆盖老旧 Windows 及 Linux。 | — |

> 徽章取各项目主要 NuGet 包；OPC 并列展示 UA 与 DA 两个包，其它主题包、扩展包与卫星包见对应 NuGet 页面。未在表中列出的其它组件（Office 扩展、各类协议驱动与皮肤等）见 [NewLifeX 组织](https://github.com/NewLifeX) 与 [newlifex.com](https://newlifex.com)。

## 新生命开发团队

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

新生命团队（NewLife）成立于 2002 年，二十余年专注 .NET、物联网与 AI 技术生态，主导开源项目近百个（生态版图收录 48 个主干项目），以“学无先后达者为师”为信条。

开源项目覆盖电力、物流快递、医疗健康、汽车电子、工业控制、教育、跨境电商、企业管理、互联网、大数据与信创等行业，为这些行业提供软硬件一体化解决方案。

开源组件在 NuGet 累计下载 <!--nuget-total:start-->6.97M<!--nuget-total:end--> 次（全生态口径，截至 2026-12）。

官网：https://newlifex.com · 开源组织：https://github.com/NewLifeX · NuGet：https://www.nuget.org/profiles/newlife

<details>
<summary>微信公众号：智能大石头（扫码关注）</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## 许可证

MIT，保留版权声明即可自由使用于商业 / 开源项目。

---
