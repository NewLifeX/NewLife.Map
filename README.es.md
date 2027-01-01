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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> Esta traducción puede estar desactualizada; la referencia es la [versión en inglés](README.md).

NewLife.Map es una biblioteca de componentes de mapas que unifica Baidu, AMap, Tencent, Tianditu y la plataforma empresarial de API de mapas tras una única interfaz. Oculta las diferencias entre proveedores y ofrece geocodificación, geocodificación inversa, cálculo de distancias, conversión de coordenadas y corte de circuito multi-clave.

Origen: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## Estructura del repositorio
| Proyecto | Rol | Descripción |
| ---- | ---- | ---- |
| `NewLife.Map` | Biblioteca de componentes de mapas (paquete NuGet) | Interfaz unificada `IMap` + adaptadores multiproveedor + conversión de coordenadas + corte de circuito de claves |
| `MapApi` | Plataforma empresarial de API de mapas (servicio web) | Agregación multiproveedor + caché GeoHash multinivel + panel de administración Cube |
| `XUnitTest` | Pruebas unitarias | Pruebas de geocodificación / geocodificación inversa / distancia / conversión de coordenadas por proveedor (los casos de integración con servicios reales se omiten de forma predeterminada) |

## Documentación
- [Requisitos](Doc/需求文档.md) — visión, objetivos principales, requisitos funcionales, lista de pendientes
- [Lista de funciones](Doc/功能清单.md) — códigos de módulo/función con seguimiento tridimensional (implementación/pruebas/comentarios)
- [Arquitectura](Doc/架构设计.md) — capas, componentes, flujos clave y decisiones de diseño
- [Análisis competitivo](Doc/竞品分析.md) — matriz comparativa y análisis de brechas frente a Geocoding.net / ProjNET / envoltorios nacionales de un solo proveedor

## Características
- Interfaz unificada `IMap` que oculta las diferencias entre Baidu / AMap / Tencent / Tianditu / autoalojado empresarial (NewLifeMap); cambiar de proveedor no requiere cambios de código
- Geocodificación (dirección → coordenadas) / geocodificación inversa (coordenadas → dirección), fusionando automáticamente la información semántica de los POI para completar los componentes de la dirección
- Distancia de ruta / tiempo de conducción, con los parámetros de estrategia propios de cada proveedor abstraídos
- Consultas de divisiones administrativas (AMap / Tencent), búsqueda de POI / regiones (Baidu / Tianditu), ubicación por IP (Baidu / Tencent / resolución en línea de la plataforma)
- Conversión de sistemas de coordenadas: fórmulas sin conexión integradas para WGS84 / GCJ02 / BD09 + conversión por lotes en línea del proveedor (el mapeo especial from/to de Baidu está encapsulado)
- Rotación de múltiples claves con corte de circuito automático + recuperación programada; que una clave sea limitada o bloqueada no afecta a la disponibilidad general
- Limitación de velocidad por token bucket mediante `MaxQps` y estadísticas de solicitudes (total / tasa de éxito / latencia media), evitando que una clave sea bloqueada por solicitudes de alta frecuencia
- Lanzamiento opcional de excepciones mediante `ThrowException`, lo que facilita el tratamiento unificado en capas superiores
- Varios marcos de destino: net45 / net461 / netstandard2.0 / netstandard2.1 (compatible con proyectos heredados y .NET moderno)
- Firmado con nombre seguro, apto para reflexión y sistemas de complementos
- Localización en tiempo de ejecución integrada: 11 idiomas con el inglés como origen y respaldo; los mensajes de excepción, los registros y los metadatos del ensamblado se traducen mediante tablas de idioma de tiempo de compilación
- Integración con el registro Stardust: el proveedor `NewLifeMap` descubre automáticamente las direcciones de los servidores, lo que permite cambiar sin fisuras entre múltiples instancias / despliegues azul-verde

## Instalación
```bash
# Estable
dotnet add package NewLife.Map
# Vista previa (basada en fecha)
dotnet add package NewLife.Map --prerelease
```

## Inicio rápido
```csharp
using NewLife.Map;
using NewLife.Data;

// Elija un proveedor concreto (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // Separe varias claves con comas

// 1. Geocodificación directa: dirección -> coordenadas
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. Geocodificación inversa: coordenadas -> dirección
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. Distancia (conducción)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. Conversión de coordenadas (fórmulas sin conexión)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> Las coordenadas deben usar coordenadas esféricas (longitud/latitud); la salida es un punto en el sistema de coordenadas BD09.

## Creación dinámica mediante la fábrica
```csharp
var m1 = Map.Create("Baidu");           // Coincide automáticamente con el sufijo *Map
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// O crear mediante enumeración
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` se asigna después de la instanciación; varias claves se separan con comas y rotan internamente.

## Proveedores de mapas
| Proveedor | Clase | Capacidades principales | Notas |
| ------ | ---- | -------- | ---- |
| Mapas Baidu | `BaiduMap` | Geocodificación / geocodificación inversa / distancia / búsqueda de POI / ubicación por IP / conversión de coordenadas (en línea + sin conexión) | `KeyName=ak` |
| AMap | `AMap` | Geocodificación / geocodificación inversa / distancia / divisiones administrativas | `KeyName=key` |
| Mapas Tencent | `WeMap` | Geocodificación / geocodificación inversa / distancia / ubicación por IP / divisiones administrativas | `KeyName=key` |
| Tianditu | `TianDiTu` | Geocodificación / geocodificación inversa / distancia (con puntos de paso) / búsqueda de POI | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | Geocodificación / geocodificación inversa (código abierto, gratuito, sin clave, WGS84) | No requiere clave |
| Plataforma NewLife Map | `NewLifeMap` | API de agregación empresarial (se conecta a la plataforma MapApi) | Descubrimiento de servicios mediante Stardust |

> Para añadir un proveedor, consulte «Ampliar un nuevo proveedor de mapas» más abajo y siga el patrón de AMap/BaiduMap.

## Conversión de sistemas de coordenadas
| Nombre | Descripción | Proveedores habituales |
| ---- | -------- | ---- |
| WGS84 | Estándar GPS internacional | Posicionamiento bruto del dispositivo |
| GCJ02 | Desplazamiento aplicado por la Oficina Estatal de Topografía y Cartografía | AMap / Tencent / la mayoría de los mapas en línea chinos |
| BD09 | Desplazamiento de Baidu | Baidu |

```csharp
// Conversión por fórmula sin conexión, no consume cuota del proveedor
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Conversión por lotes en línea de Baidu, los índices from/to ya están encapsulados
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## Rotación de múltiples AppKey y corte de circuito
- Pase `AppKey="k1,k2,k3"`; cada solicitud incrementa un índice y toma el resto para rotar
- Cuando una respuesta coincide con palabras clave de invalidación (como `TOO_FREQUENT` / `LIMIT` / `INVALID`), se llama a `RemoveKey()` para retirar temporalmente esa clave
- Las claves retiradas entran en `_pendingKeys` y un temporizador `TimerX` las revisa para restaurarlas automáticamente al vencer
- Política de tiempo de recuperación: actualmente la proporciona quien llama (por ejemplo, 1 hora)

## Plataforma de agregación NewLifeMap
`NewLifeMap` apunta a la plataforma integrada `MapApi` de API de mapas empresarial. La plataforma agrega varios proveedores y almacena en caché los resultados, de modo que los clientes no necesitan conocer las diferencias subyacentes.

```csharp
// Opción 1: especificar el servidor directamente
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// Opción 2: inyección de dependencias + resolución automática de direcciones con el registro Stardust
services.AddSingleton<IMap, NewLifeMap>();
// El constructor NewLifeMap(IServiceProvider) intenta: IRegistry -> StarFactory
```

- El `ApiHttpClient` vinculado actualiza automáticamente la lista de direcciones de servidores, lo que permite cambiar sin fisuras durante despliegues de múltiples réplicas / azul-verde de MapApi
- La plataforma expone los puntos finales unificados `GET /Map/Geo`, `/Map/ReverseGeo` (geocodificación inversa), `/Map/GeoAddress` (geocodificación directa) y `/Map/Distance` (distancia); una caché GeoHash de cuatro niveles (6–9 caracteres) reduce las llamadas a los proveedores

## Tratamiento de errores
- Predeterminado: una respuesta no satisfactoria no lanza excepción; el método devuelve `null`
- Con `map.ThrowException = true;` se lanza una `Exception` para capturarla de forma unificada en la capa externa
- Información de depuración de la última solicitud: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## Resumen de la API
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
Extensiones (específicas del proveedor):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // Búsqueda de POI / regiones de BaiduMap / Tianditu
Task<IList<GeoArea>> GetAreaAsync(...);       // Divisiones administrativas de AMap
Task<IDictionary<string, object?>> IpLocationAsync(...); // Ubicación por IP de BaiduMap / WeMap
```

## Ampliar un nuevo proveedor de mapas
1. Cree una clase `XXXMap : Map, IMap`
2. Configure `Server` / `KeyName`
3. Sobrescriba `InvokeAsync<T>` para analizar la estructura de respuesta unificada y los códigos de error del proveedor
4. Implemente `GetGeoAsync` / `GetReverseGeoAsync` / otras capacidades necesarias
5. Si hay señales propias del proveedor de limitación de velocidad / invalidación, sobrescriba `IsValidKey` para devolver true y activar la retirada temporal
6. Regístrelo en el constructor estático de `MapFactory` con `Register<XXXMap>(MapKinds.XXX)`
7. Envíe pruebas unitarias que cubran la funcionalidad principal y los casos límite

## Pruebas unitarias
El repositorio contiene el proyecto `XUnitTest`; la solución es `NewLife.Map.slnx` (nuevo formato XML de VS 2026 / .NET 10):
- De forma predeterminada se ejecutan **pruebas deterministas**: 84 casos; un servicio stub HTTP local cubre la construcción de URL y el análisis de respuestas de cada proveedor; la ejecución tarda entre 0,4 y 1 segundo y funciona de forma estable en todos los RID (incluida la CI)
- Las pruebas en línea de proveedores reales / OSM / plataforma están marcadas como `Category=Integration` y se **omiten de forma predeterminada** mediante `IntegrationFact`; «Ejecutar todo» en el Explorador de pruebas de VS se comporta igual que `dotnet test`
- Para habilitar las pruebas de integración: primero defina la variable de entorno `NEWLIFE_MAP_INTEGRATION=1` y luego ejecute con `--filter "Category=Integration"`
- Guarde las claves reales en secretos de usuario locales o variables de entorno; nunca las confirme en el repositorio

Ejecución (Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # Opcional: integración en entorno real
```

## Compilación
```bash
dotnet build -c Release
```
La salida (compilación multiframework) se encuentra en `Bin/`.

## Pruebas de compatibilidad (CI)
Se activan en push / PR y cubren los RID principales:
- Matriz de pruebas unitarias: win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch, emulación QEMU + SDK .NET de Loongson, véase `test.yml`)
- Matriz de humo NativeAOT: los mismos cuatro RID (proyecto `AotSmoke`, 19 escenarios), véase `aot.yml`

## Hoja de ruta / TODO
> Todo completado el 2026-08-04: limitación de velocidad concurrente (MAP-12), métricas de fallos (MAP-13), comparación de rendimiento (MAP-14)

## Versionado
Versión mayor = cambios de compatibilidad; versión menor = nuevas funciones; revisión = correcciones / optimizaciones. `VersionSuffix` incluye una fecha para identificar fácilmente la compilación.

## Contribuir
Se aceptan issues / PR: errores, optimizaciones de rendimiento, soporte de más mapas, documentación y pruebas. Antes de enviar, lea `.github/copilot-instructions.md` para mantener un estilo de código coherente.

## Mapa del ecosistema

El ecosistema NewLife se organiza en capas según sus dependencias, y cada proyecto tiene su propio versionado y ciclo de publicación. El siguiente mapa es idéntico literalmente en todos los repositorios de NewLife; cada proyecto enlaza a su repositorio de código y a su paquete de NuGet correspondiente.

| Proyecto | Qué hace | Descargas |
| --- | --- | --- |
| **Fundación** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Biblioteca núcleo que sustenta el ecosistema NewLife: reúne en un solo lugar registro de logs, configuración, caché, red, serialización, programación de tareas y seguimiento APM, con alto rendimiento y bajas asignaciones de memoria. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware de datos .NET de alto rendimiento: sostiene tablas individuales de escala de diez mil millones de filas mediante caché multinivel, particionado automático de tablas y bases de datos, y consultas fuertemente tipadas; compatible con decenas de bases de datos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Biblioteca de comunicación de red .NET de alto rendimiento: compatible con TCP/UDP y el protocolo SRMP, con mediciones en una sola máquina de 1,77 millones de pps y 4 millones de conexiones persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unificado de comunicación remota para .NET: transporta RPC, notificaciones en streaming, comandos a dispositivos y actualizaciones automáticas mediante SRMP, HTTP y WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de servicios multiplataforma para aplicaciones .NET de ejecución prolongada: instala el programa como servicio del sistema y ofrece de forma unificada arranque, parada, supervisión, reinicio y recuperación automática. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Conjunto de plantillas `dotnet new` para proyectos NewLife: cubre paneles de administración, WebApi, capas de datos, tareas en segundo plano, servicios del sistema y servicios de red. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Almacenamiento de datos y mensajería** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Cliente Redis .NET de alto rendimiento: latencia de microsegundos, grupo de conexiones y cola de mensajes integrados, y adaptación a Redis de Alibaba Cloud, Tencent Cloud y Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Cliente RocketMQ .NET totalmente administrado: accede mediante los protocolos Remoting y gRPC, sin dependencias de terceros, y se adapta a Apache RocketMQ y a numerosas colas de mensajes en la nube. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementación del protocolo MQTT sin dependencias de terceros: el mismo paquete incluye cliente y Broker, cubre de la versión 3.1 a la 5.0 e incorpora clúster, puente y motor de reglas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de datos híbrida escrita en C# puro: funciona en modo embebido o en red y combina en un solo motor almacenamiento relacional, series temporales, colas de mensajes y clave-valor; copiar la carpeta basta para respaldar y migrar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Controlador ADO.NET de MySQL en C# puro y sin dependencias de terceros: mejora el rendimiento con escritura por lotes canalizada y asincronía de extremo a extremo, y es compatible con XCode y EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Controlador ADO.NET de TDengine en C# puro: elige automáticamente REST, WebSocket o RPC nativo según la dirección; los dos primeros no requieren bibliotecas dinámicas locales. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Controlador ADO.NET en C# puro y sin dependencias de terceros: un solo paquete es compatible con PrestoDB y Trino, se integra preferentemente con XCode y admite EF Core/EF6 en modo de solo lectura. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web y distribuido** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infraestructura para el desarrollo rápido de paneles de administración .NET: definir una entidad basta para obtener un panel con permisos de usuario y API estándar; incluye SSO, servidor OAuth y soporte para múltiples inquilinos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Interfaz frontend Vue 3 + Element Plus para Cube: basta con definir controladores y metadatos de campos en el backend para obtener páginas CRUD utilizables; admite sobrescritura parcial y ensamblaje de microfrontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Interfaz frontend React 19 + Ant Design 6 para Cube: genera listas y formularios a partir de los metadatos de campos del backend; basta con referenciar el paquete junto a NewLife.Cube para obtener un panel de administración completo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Reúne en una sola plataforma el registro y descubrimiento de servicios, la configuración, la supervisión, el despliegue y la puerta de enlace de aplicaciones distribuidas; basta con añadir dos líneas de código a la aplicación e instalar un agente en cada nodo para integrarse. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plataforma .NET pura de programación distribuida de tareas y cálculo de datos en tiempo real: divide las tareas grandes en fragmentos paralelos y reintenta automáticamente los fallos; el negocio solo necesita escribir un Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaz y visión** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Biblioteca base de IA de código abierto para .NET: conecta 47 proveedores de servicios de modelos mediante la interfaz unificada IChatClient y ofrece llamadas a funciones, MCP, capacidades multimodales y multiagente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistema web de conversación estándar y puerta de enlace de IA de código abierto basado en NewLife.AI: ofrece conversación con varios modelos, gestión de habilidades y de uso, y puede desplegarse por separado o incrustarse en ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Biblioteca de imágenes .NET totalmente administrada: decodifica y codifica varios formatos, procesa píxeles y realiza renderizado 2D sin componentes gráficos del sistema, y es compatible con NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework de interfaz multiplataforma para HMI de control industrial, paneles de supervisión y ofimática con tecnología nacional: ofrece árbol de interfaz, diseño, estilos y enrutamiento de entrada totalmente administrados, con puente nativo preferente y dibujo propio como respaldo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Biblioteca de comprensión visual para .NET: transforma píxeles en resultados de texto, códigos de barras, objetos y rostros que se pueden consultar y utilizar para tomar decisiones, con motor de reconocimiento intercambiable. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Biblioteca de aprendizaje automático para .NET sobre datos tabulares y de flujo continuo: convierte tablas de negocio en modelos desplegables en cuatro pasos —cargar datos, entrenar, guardar y predecir— y reutiliza entrenamientos externos mediante ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrial e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Biblioteca estándar de Internet de las Cosas: define interfaces de controlador, modelos de dispositivos y contratos de transporte unificados que desacoplan la plataforma IoT de los controladores de hardware, e incluye controladores comunes como puerto serie, TCP y HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Biblioteca del protocolo industrial Modbus: incluye maestro y esclavo, cubre 19 códigos de función y transportes TCP/UDP/RTU/ASCII, y admite adquisición por lotes combinando direcciones contiguas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Biblioteca del protocolo Siemens S7: accede de forma totalmente administrada a las series S7-200 a S7-1500, lee y escribe bloques de datos (DB) y áreas de entradas y salidas, incluye un simulador de PLC y puede usarse como controlador estándar de IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca del protocolo de PLC Omron: cubre modelos de Ethernet y de puerto serie mediante FINS/TCP, FINS/UDP y HostLink, con lectura y escritura de áreas de memoria y supervisión de dispositivos sin dependencias de terceros. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Biblioteca de comunicación para PLC Mitsubishi: cubre las series FX, Q, iQ-R y otras mediante FxLinks por puerto serie y tramas Ethernet MC y SLMP; es totalmente administrada y no depende de bibliotecas comerciales con licencia. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Controlador de comunicación para PLC Schneider: analiza direcciones nativas como %MW, %M, %I y %QW mediante Modbus TCP y oculta los detalles del protocolo con lectura y escritura por etiquetas y conversión automática de tipos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Controlador de los protocolos OPC UA y OPC DA: unifica ambos tipos de servidor OPC tras una interfaz de lectura y escritura de puntos IoT que devuelve códigos de calidad y marcas de tiempo, pensada para control de procesos y adquisición en la industria manufacturera. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pila del protocolo de automatización de edificios BACnet/IP: implementación totalmente administrada con descubrimiento de dispositivos, lectura y escritura de propiedades, suscripción a cambios COV y tratamiento de alarmas; dispone de cliente y servidor y puede actuar como controlador de plataformas IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pila completa de servidores de red y de aplicación LoRaWAN: implementada en C# puro, conecta puertas de enlace Semtech y realiza el registro OTAA/ABP, la programación de enlaces descendentes Class A/C y la persistencia de datos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plataforma IoT ligera y puerta de enlace de borde: recoge datos de dispositivos con los controladores de NewLife.IoT, los comunica por HTTP/MQTT y transmite órdenes de control; puede usarse como base para plataformas personalizadas. | — |
| **Telemática vehicular** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Cadena completa de localización y supervisión vehicular JT/T 808: cubre las tres versiones del protocolo (2011, 2013 y 2019) y más de 70 cuerpos de mensaje, e incluye puerta de enlace TCP, gestión web y servicios de consumo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocolo de interconexión entre plataformas regulatorias JT/T 809: proporciona cliente y servidor para plataformas de supervisión de transporte de nivel superior e inferior, admite cifrado del enlace y cubre las tres versiones 2011/2013/2019 de mensajes de negocio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de vídeo a bordo JT/T 1078: analiza RTP y lo remultiplexa a FLV/fMP4; ofrece acceso TCP/UDP, transmisión en directo por HTTP/WebSocket y reproducción de grabaciones. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componentes de dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Biblioteca de documentos de oficina de código abierto para .NET: lee y escribe Excel, Word, PPT, PDF y otros formatos sin dependencias externas, y ofrece instantáneas estructurales y parches por anclas para la edición asistida por IA. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Biblioteca multiplataforma de procesamiento de audio para .NET: prioriza la implementación totalmente administrada de códecs, DSP, preprocesamiento de voz y lectura y escritura de contenedores, con una cadena de señal que se puede combinar libremente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Biblioteca de vídeo .NET para supervisión IoT y streaming en tiempo real: organiza códecs, contenedores y envío de flujos mediante una API a nivel de fotograma, y cubre escenarios como ONVIF y GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Unifica los servicios geográficos de Baidu, AMap, Tencent, Tianditu y otros mediante una sola interfaz IMap, con conversión de coordenadas y protección por circuit breaker para varias claves; cambiar de proveedor no requiere modificar el código de negocio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Biblioteca de geolocalización IPv4 para servidores: sin conexión realiza búsquedas binarias sobre memoria mapeada para evitar cargar toda la tabla, en línea es opcional y usa caché, y los archivos de datos se actualizan automáticamente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Biblioteca sin conexión de festivos chinos para control de asistencia, turnos y facturación: incluye los calendarios de vacaciones y días de ajuste laboral de cada año, puede calcular años futuros y añade el calendario lunar y los veinticuatro términos solares. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Herramientas y productos** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caja de herramientas sin conexión y multiplataforma para desarrolladores y operaciones: reúne generación de código, depuración de redes y dispositivos industriales, cifrado y descifrado, expresiones regulares y procesamiento de texto, entre otras capacidades habituales. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Biblioteca para controlar el orden de ejecución de pruebas xUnit: permite ejecutarlas en el orden del código fuente o establecer prioridades con el atributo TestOrder, para que las pruebas con dependencias se ejecuten según lo esperado. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host de servidor proxy: un solo proceso aloja a la vez reenvío de puertos NAT, proxy HTTP directo e inverso; puede instalarse como servicio del sistema y admite recarga en caliente de la configuración y NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plataforma Git autoalojada lista para usar: admite repositorios públicos y privados, permisos de equipo y personales en dos niveles, y ofrece navegación de código, revisión con Blame y auditoría de operaciones. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instalador del entorno de ejecución .NET que puede iniciarse desde hosts antiguos: elige automáticamente la versión LTS/STS según el sistema y la instala de forma silenciosa, incluso en Windows y Linux antiguos. | — |

> Las insignias corresponden al paquete NuGet principal de cada proyecto; OPC muestra juntos los dos paquetes UA y DA, y los demás paquetes de temas, extensiones y satélites figuran en su página de NuGet. Los demás componentes no incluidos en la tabla (extensiones de Office, controladores de protocolo, temas de interfaz, etc.) están en la [organización NewLifeX](https://github.com/NewLifeX) y en [newlifex.com](https://newlifex.com).

## Equipo

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

El equipo NewLife se fundó en 2002 y lleva más de veinte años dedicado al ecosistema tecnológico .NET, Internet de las Cosas e IA. Lidera cerca de cien proyectos de código abierto, de los cuales 48 son proyectos principales recogidos en el mapa del ecosistema, y se guía por el lema «en el aprendizaje no hay antigüedad: quien domina es maestro».

Los proyectos de código abierto abarcan sectores como energía eléctrica, logística y paquetería, salud, electrónica automotriz, control industrial, educación, comercio electrónico transfronterizo, gestión empresarial, Internet, big data y tecnología de la información de innovación nacional, y ofrecen a estos sectores soluciones integradas de software y hardware.

Los componentes de código abierto acumulan <!--nuget-total:start-->6.97M<!--nuget-total:end--> descargas en NuGet (cómputo de todo el ecosistema, a fecha de 2026-12).

Sitio web: https://newlifex.com · Organización de código abierto: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Cuenta oficial de WeChat: 智能大石头 (escanea para seguir)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licencia
MIT; conserve el aviso de copyright y podrá usarlo libremente en proyectos comerciales / de código abierto.

---

