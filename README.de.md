# NewLife.Map - Einheitliche Kartenbibliothek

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> Diese Übersetzung kann hinter der [englischen Version](README.md) zurückliegen; maßgeblich ist die englische Fassung.

NewLife.Map ist eine Kartenkomponentenbibliothek, die Baidu, AMap, Tencent, Tianditu und die unternehmenseigene Karten-API-Plattform hinter einer einzigen Schnittstelle vereint. Sie verbirgt die Unterschiede der Anbieter und bietet Geokodierung, Reverse-Geokodierung, Entfernungsberechnung, Koordinatentransformation und Multi-Key-Circuit-Breaking.

Quelle: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## Repository-Aufbau
| Projekt | Rolle | Beschreibung |
| ---- | ---- | ---- |
| `NewLife.Map` | Kartenkomponentenbibliothek (NuGet-Paket) | Einheitliche `IMap`-Schnittstelle + Multi-Provider-Adapter + Koordinatentransformation + Key-Circuit-Breaking |
| `MapApi` | Unternehmens-Karten-API-Plattform (Webdienst) | Multi-Provider-Aggregation + mehrstufiger GeoHash-Cache + Cube-Verwaltungsbackend |
| `XUnitTest` | Unit-Tests | Geokodierungs-/Reverse-Geokodierungs-/Entfernungs-/Koordinatentransformationstests je Anbieter (Integrationstests mit echten Diensten werden standardmäßig übersprungen) |

## Dokumentation
- [Anforderungen](Doc/需求文档.md) — Vision, Kernziele, funktionale Anforderungen, Zurückstellungsliste
- [Funktionsliste](Doc/功能清单.md) — Modul-/Funktionscodes mit dreidimensionaler Statusverfolgung (Implementierung/Tests/Kommentare)
- [Architektur](Doc/架构设计.md) — Schichtung, Komponenten, Kernabläufe und Entwurfsentscheidungen
- [Wettbewerbsanalyse](Doc/竞品分析.md) — Vergleichsmatrix und Gap-Analyse gegenüber Geocoding.net / ProjNET / nationalen Einzelanbieter-Wrappern

## Funktionen
- Einheitliche `IMap`-Schnittstelle, die die Unterschiede zwischen Baidu / AMap / Tencent / Tianditu / unternehmenseigenem Hosting (NewLifeMap) verbirgt; ein Anbieterwechsel erfordert keine Codeänderungen
- Geokodierung (Adresse → Koordinaten) / Reverse-Geokodierung (Koordinaten → Adresse), wobei POI-Semantikinformationen automatisch zusammengeführt werden, um Adressbestandteile zu vervollständigen
- Routenentfernung / Fahrzeit, wobei anbieterspezifische Strategieparameter abstrahiert sind
- Abfragen von Verwaltungsgliederungen (AMap / Tencent), POI-/Regionssuche (Baidu / Tianditu), IP-Standortbestimmung (Baidu / Tencent / Online-Auflösung der Plattform)
- Koordinatensystemtransformation: integrierte Offline-Formeln für WGS84 / GCJ02 / BD09 + Online-Stapelkonvertierung der Anbieter (Baidus spezielles from/to-Mapping ist gekapselt)
- Rotation mehrerer Keys mit automatischem Circuit-Breaking + geplanter Wiederherstellung; ein ratenbegrenzter oder gesperrter Key beeinträchtigt die Gesamtverfügbarkeit nicht
- Token-Bucket-Ratenbegrenzung über `MaxQps` und Anforderungsstatistiken (Gesamt / Erfolgsrate / durchschnittliche Latenz), damit ein einzelner Key nicht durch hochfrequente Anforderungen gesperrt wird
- Optionales Auslösen von Ausnahmen über `ThrowException`, was eine einheitliche Behandlung in höheren Schichten erleichtert
- Mehrere Zielframeworks: net45 / net461 / netstandard2.0 / netstandard2.1 (kompatibel mit Legacy-Projekten und modernem .NET)
- Mit starkem Namen signiert, geeignet für Reflexion und Plug-in-Systeme
- Integrierte Laufzeitlokalisierung: 11 Sprachen mit Englisch als Quelle und Fallback; Ausnahmemeldungen, Protokolle und Assembly-Metadaten werden über Kompilierzeit-Sprachtabellen übersetzt
- Integration in die Stardust-Registrierung: Der Anbieter `NewLifeMap` ermittelt Serveradressen automatisch und ermöglicht so einen nahtlosen Wechsel zwischen mehreren Instanzen / Blue-Green-Deployments

## Installation
```bash
# Stabil
dotnet add package NewLife.Map
# Vorschau (datumsbasiert)
dotnet add package NewLife.Map --prerelease
```

## Schnellstart
```csharp
using NewLife.Map;
using NewLife.Data;

// Einen konkreten Kartenanbieter wählen (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // Mehrere Keys durch Kommas trennen

// 1. Vorwärts-Geokodierung: Adresse -> Koordinaten
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. Reverse-Geokodierung: Koordinaten -> Adresse
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. Entfernung (Fahren)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. Koordinatentransformation (Offline-Formeln)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> Koordinaten müssen sphärische Koordinaten (Längengrad/Breitengrad) verwenden; die Ausgabe ist ein Punkt im BD09-Koordinatensystem.

## Dynamische Erstellung über die Factory
```csharp
var m1 = Map.Create("Baidu");           // Entspricht automatisch dem *Map-Suffix
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// Oder über die Enumeration erstellen
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` wird nach der Instanziierung gesetzt; mehrere Keys werden durch Kommas getrennt und intern rotiert.

## Kartenanbieter
| Anbieter | Klasse | Hauptfunktionen | Hinweise |
| ------ | ---- | -------- | ---- |
| Baidu Maps | `BaiduMap` | Geokodierung / Reverse-Geokodierung / Entfernung / POI-Suche / IP-Standort / Koordinatentransformation (online + offline) | `KeyName=ak` |
| AMap | `AMap` | Geokodierung / Reverse-Geokodierung / Entfernung / Verwaltungsgliederungen | `KeyName=key` |
| Tencent Maps | `WeMap` | Geokodierung / Reverse-Geokodierung / Entfernung / IP-Standort / Verwaltungsgliederungen | `KeyName=key` |
| Tianditu | `TianDiTu` | Geokodierung / Reverse-Geokodierung / Entfernung (mit Wegpunkten) / POI-Suche | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | Geokodierung / Reverse-Geokodierung (Open Source, kostenlos, kein Key, WGS84) | Kein Key erforderlich |
| NewLife Map Platform | `NewLifeMap` | Unternehmens-Aggregations-API (verbindet sich mit der MapApi-Plattform) | Service-Discovery über Stardust |

> Um einen Anbieter hinzuzufügen, siehe „Einen neuen Kartenanbieter erweitern“ unten und folge dem Muster von AMap/BaiduMap.

## Koordinatensystemtransformation
| Name | Beschreibung | Übliche Anbieter |
| ---- | -------- | ---- |
| WGS84 | Internationaler GPS-Standard | Rohdaten der Gerätepositionierung |
| GCJ02 | Vom Staatlichen Amt für Vermessung und Kartographie angewendeter Versatz | AMap / Tencent / die meisten chinesischen Online-Karten |
| BD09 | Baidu-Versatz | Baidu |

```csharp
// Offline-Formelkonvertierung, verbraucht kein Anbieterkontingent
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Online-Stapelkonvertierung von Baidu, from/to-Indexwerte bereits gekapselt
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## AppKey-Rotation und Circuit-Breaking
- `AppKey="k1,k2,k3"` übergeben; jede Anforderung erhöht einen Index und bildet den Rest zur Rotation
- Wenn eine Antwort auf Ungültigkeits-Schlüsselwörter (z. B. `TOO_FREQUENT` / `LIMIT` / `INVALID`) passt, wird `RemoveKey()` aufgerufen, um diesen Key vorübergehend außer Betrieb zu nehmen
- Außer Betrieb genommene Keys landen in `_pendingKeys` und werden von einem `TimerX`-Timer geprüft und bei Fälligkeit automatisch wiederhergestellt
- Wiederherstellungszeit: wird derzeit vom Aufrufer übergeben (z. B. 1 Stunde)

## NewLifeMap-Aggregationsplattform
`NewLifeMap` verweist auf die integrierte Unternehmens-Karten-API-Plattform `MapApi`. Die Plattform aggregiert mehrere Anbieter und cached Ergebnisse, sodass Clients die zugrunde liegenden Unterschiede nicht kennen müssen.

```csharp
// Option 1: Server direkt angeben
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// Option 2: Dependency Injection + automatische Adressauflösung über die Stardust-Registrierung
services.AddSingleton<IMap, NewLifeMap>();
// Der Konstruktor NewLifeMap(IServiceProvider) versucht: IRegistry -> StarFactory
```

- Der gebundene `ApiHttpClient` aktualisiert die Serveradressliste automatisch und ermöglicht so einen nahtlosen Wechsel bei MapApi-Deployments mit mehreren Replikaten / Blue-Green
- Die Plattform stellt die einheitlichen Endpunkte `GET /Map/Geo`, `/Map/ReverseGeo` (Reverse-Geokodierung), `/Map/GeoAddress` (Vorwärts-Geokodierung) und `/Map/Distance` (Entfernung) bereit; ein vierstufiger GeoHash-Cache (6–9 Zeichen) reduziert Anbieteraufrufe

## Fehlerbehandlung
- Standard: Eine nicht erfolgreiche Antwort löst keine Ausnahme aus; die Methode gibt `null` zurück
- Mit `map.ThrowException = true;` wird eine `Exception` ausgelöst, die in der äußeren Schicht einheitlich abgefangen werden kann
- Debug-Informationen der letzten Anforderung: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## API-Übersicht
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
Erweiterungen (anbieterspezifisch):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // POI-/Regionssuche von BaiduMap / Tianditu
Task<IList<GeoArea>> GetAreaAsync(...);       // Verwaltungsgliederungen von AMap
Task<IDictionary<string, object?>> IpLocationAsync(...); // IP-Standort von BaiduMap / WeMap
```

## Einen neuen Kartenanbieter erweitern
1. Eine Klasse `XXXMap : Map, IMap` erstellen
2. `Server` / `KeyName` setzen
3. `InvokeAsync<T>` überschreiben, um die einheitliche Antwortstruktur und die Fehlercodes des Anbieters zu analysieren
4. `GetGeoAsync` / `GetReverseGeoAsync` / weitere benötigte Fähigkeiten implementieren
5. Bei anbieterspezifischen Signalen für Ratenbegrenzung / Ungültigkeit `IsValidKey` überschreiben, um true zurückzugeben und die vorübergehende Außerbetriebnahme auszulösen
6. Im statischen Konstruktor von `MapFactory` mit `Register<XXXMap>(MapKinds.XXX)` registrieren
7. Unit-Tests einreichen, die die Hauptfunktionalität und Randfälle abdecken

## Unit-Tests
Das Repository enthält das Projekt `XUnitTest`; die Lösung ist `NewLife.Map.slnx` (neues XML-Format von VS 2026 / .NET 10):
- Standardmäßig werden **deterministische Tests** ausgeführt: 84 Fälle; ein lokaler HTTP-Stub-Dienst deckt die URL-Konstruktion und Antwortanalyse jedes Anbieters ab; die Ausführung dauert etwa 0,4–1 Sekunde und läuft zuverlässig auf allen RIDs (einschließlich CI)
- Online-Tests mit echten Anbietern / OSM / Plattform sind als `Category=Integration` markiert und werden über `IntegrationFact` **standardmäßig übersprungen**; „Alle ausführen“ im VS-Test-Explorer verhält sich wie `dotnet test`
- So aktivieren Sie Integrationstests: zuerst die Umgebungsvariable `NEWLIFE_MAP_INTEGRATION=1` setzen, dann mit `--filter "Category=Integration"` ausführen
- Echte Keys in lokalen Benutzergeheimnissen oder Umgebungsvariablen aufbewahren; niemals im Repository festschreiben

Ausführen (Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # Optional: Integration in Live-Umgebung
```

## Build
```bash
dotnet build -c Release
```
Die Ausgabe (Multiframework-Build) befindet sich in `Bin/`.

## Kompatibilitätstests (CI)
Ausgelöst bei Push / PR und decken die wichtigsten RIDs ab:
- Unit-Test-Matrix: win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch, QEMU-Emulation + Loongson .NET SDK, siehe `test.yml`)
- NativeAOT-Smoke-Matrix: dieselben vier RIDs (Projekt `AotSmoke`, 19 Szenarien), siehe `aot.yml`

## Roadmap / TODO
> Alle am 2026-08-04 abgeschlossen: nebenläufige Ratenbegrenzung (MAP-12), Fehlerstatistiken (MAP-13), Benchmark-Vergleich (MAP-14)

## Versionsschema
Hauptversion = Kompatibilitätsänderungen; Nebenversion = neue Funktionen; Revision = Fehlerbehebungen / Optimierungen. `VersionSuffix` enthält ein Datum zur einfachen Build-Identifikation.

## Mitwirken
Issues / PRs sind willkommen: Fehler, Performance-Optimierungen, Unterstützung weiterer Karten, Dokumentation und Tests. Bitte vor dem Einreichen `.github/copilot-instructions.md` lesen, um den Codestil konsistent zu halten.

## Ökosystem-Karte

NewLife ist ein geschichtetes Ökosystem aus Open-Source-Projekten, die jeweils eigene Versionen und Release-Zyklen haben. Die folgende Karte ist in allen NewLife-Repositories wortgleich; jedes Projekt verlinkt auf sein Repository und das zugehörige NuGet-Paket.

| Projekt | Funktion | Downloads |
| --- | --- | --- |
| **Grundlagen** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Die grundlegende Kernbibliothek des NewLife-Ökosystems: einheitlich für Protokollierung, Konfiguration, Caching, Netzwerk, Serialisierung, Zeitplanung und APM-Tracing – auf hohe Leistung und wenige Allokationen ausgelegt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Hochleistungs-Datenmiddleware für .NET: mehrstufiges Caching, automatisches Sharding von Tabellen und Datenbanken sowie stark typisierte Abfragen tragen Einzeltabellen mit Dutzenden Milliarden Zeilen und sind mit Dutzenden Datenbanken kompatibel. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Hochleistungs-Netzwerkbibliothek für .NET mit TCP/UDP und SRMP; auf einer Maschine gemessen 1,77 Mio. pps und 4 Mio. langlebige Verbindungen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Einheitliches .NET-Framework für Fernkommunikation: über SRMP, HTTP und WebSocket für RPC, Streaming-Push, Gerätebefehle und automatische Updates. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Plattformübergreifendes Service-Framework für lang laufende .NET-Anwendungen: installiert Programme als Systemdienst und bietet Start/Stopp, Überwachung, Neustart und Selbstheilung aus einer Hand. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | dotnet-new-Vorlagen für NewLife-Projekte: Verwaltungsbackend, WebApi, Datenschicht, Hintergrundaufgaben, Systemdienste und Netzwerkdienste. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Datenspeicher & Messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Hochleistungs-Redis-Client für .NET: Latenz im Mikrosekundenbereich, integrierter Verbindungspool und Nachrichtenwarteschlangen; angepasst an Redis-Dienste von Alibaba Cloud, Tencent Cloud und Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Vollständig verwalteter RocketMQ-Client für .NET: Anbindung über Remoting und gRPC, ohne Abhängigkeiten von Drittanbietern; geeignet für Apache RocketMQ und Message-Queue-Dienste mehrerer Clouds. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT-Implementierung ohne Abhängigkeiten von Drittanbietern: Client und Broker in einem Paket, MQTT 3.1 bis 5.0, mit Cluster, Bridging und Regelwerk ab Werk. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybride Datenbank in reinem C#: läuft eingebettet oder im Netzwerk; eine Engine vereint relationale, Zeitreihen-, Nachrichtenwarteschlangen- und Schlüssel-Wert-Speicherung. Für Backup und Umzug genügt eine Ordnerkopie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | MySQL-ADO.NET-Treiber in reinem C#, ohne Abhängigkeiten von Drittanbietern: gepipelte Batch-Schreibvorgänge und durchgängige Asynchronität erhöhen den Durchsatz; Unterstützung für XCode und EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | TDengine-ADO.NET-Treiber in reinem C#: wählt anhand der Adresse automatisch REST, WebSocket oder natives RPC; die beiden erstgenannten Varianten benötigen keine lokalen dynamischen Bibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ADO.NET-Treiber in reinem C#, ohne Abhängigkeiten von Drittanbietern: ein Paket für PrestoDB und Trino, vorrangig an XCode angepasst, mit Unterstützung für schreibgeschütztes EF Core/EF6. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & verteilt** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Schnelle Infrastruktur für .NET-Verwaltungsbackends: einmal die Entität definiert, erhält man eine Administrationsoberfläche mit Benutzerrechten und Standard-APIs; SSO, OAuth-Server und Mandantenfähigkeit sind integriert. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Frontend-Theme für Cube auf Vue 3 + Element Plus: Sobald das Backend Controller und Feldmetadaten definiert, stehen nutzbare CRUD-Seiten bereit; partielle Überschreibungen und Micro-Frontend-Montage werden unterstützt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Frontend-Theme für Cube auf React 19 + Ant Design 6: erzeugt Listen und Formulare aus den Feldmetadaten des Backends; zusammen mit NewLife.Cube genügt das Referenzieren der Pakete für ein vollständiges Verwaltungsbackend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Bündelt Registrierung/Discovery, Konfiguration, Überwachung, Releases und Gateway einer verteilten Anwendung in einer Plattform: zwei Zeilen Code in der Anwendung und ein Agent pro Knoten genügen zur Anbindung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Reine .NET-Plattform für verteilte Aufgabenplanung und Echtzeit-Datenverarbeitung: teilt große Aufgaben in parallele Shards, wiederholt Fehlschläge automatisch; in der Fachlogik genügt ein Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **KI, Oberfläche & Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Open-Source-KI-Basisbibliothek für .NET: einheitliches IChatClient-Interface für 47 Modellanbieter, mit Funktionsaufrufen, MCP, Multimodalität und Multi-Agent-Unterstützung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Open-Source-Webchat-System und KI-Gateway auf Basis von NewLife.AI: Unterhaltungen mit mehreren Modellen sowie Skill- und Verbrauchsverwaltung; eigenständig bereitstellbar oder in ASP.NET Core einbettbar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Vollständig verwaltete .NET-Grundbibliothek für Bilder: mehrformatige Kodierung und Dekodierung, Pixelverarbeitung und 2D-Rendering ohne Grafikkomponenten des Systems; NativeAOT-fähig. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plattformübergreifendes UI-Framework für industrielle HMI, Monitoring-Panels und souveräne Büroanwendungen: Die verwaltete Schicht liefert UI-Baum, Layout, Stile und Eingabe-Routing; native Brücken haben Vorrang, eigenes Zeichnen dient als Rückfallebene. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliothek für visuelles Verstehen in .NET: macht aus Pixeln durchsuchbare und entscheidungsfähige Ergebnisse zu Text, Barcodes, Objekten und Gesichtern; die Erkennungs-Engine ist austauschbar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine-Learning-Bibliothek für tabellarische und streamende Daten in .NET: In vier Schritten – Daten abrufen, trainieren, speichern, vorhersagen – werden Fachtabellen zu einsatzfähigen Modellen; über ONNX lassen sich extern trainierte Ergebnisse wiederverwenden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT-Standardbibliothek: definiert einheitliche Treiberschnittstellen, Gerätemodelle und Transportverträge, entkoppelt IoT-Plattformen von Hardwaretreibern und liefert allgemeine Treiber für serielle Schnittstellen, TCP, HTTP und mehr. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Modbus-Protokollbibliothek für die Industrie: Master und Slave, 19 Funktionscodes und die Übertragungsarten TCP, UDP, RTU und ASCII; aufeinanderfolgende Adressen lassen sich für die Batch-Erfassung zusammenfassen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens-S7-Protokollbibliothek: rein verwalteter Zugriff auf die Reihen S7-200 bis S7-1500, Lesen und Schreiben von DB- sowie Ein- und Ausgangsbereichen, integrierter SPS-Simulator und Einsatz als Standard-IoT-Treiber. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron-SPS-Protokollbibliothek: über FINS/TCP, FINS/UDP und HostLink für Geräte mit Netzwerk- oder serieller Schnittstelle; ohne Abhängigkeiten von Drittanbietern werden Speicherbereiche gelesen, geschrieben und Geräte überwacht. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Kommunikationsbibliothek für Mitsubishi-SPS: über serielles FxLinks sowie MC- und SLMP-Ethernet-Frames für die Reihen FX, Q, iQ-R und weitere; rein verwaltet und ohne kommerzielle Lizenzbibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Kommunikationstreiber für Schneider-SPS: liest und schreibt native Adressen wie %MW, %M, %I und %QW über Modbus TCP; tagbasiertes Lesen und Schreiben sowie automatische Typumwandlung kapseln die Protokolldetails. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC-UA- und OPC-DA-Treiber: vereinheitlicht beide OPC-Servertypen unter einer Schnittstelle zum Lesen und Schreiben von IoT-Punkten; Ergebnisse enthalten Qualitätskennzeichen und Zeitstempel, gedacht für Prozesssteuerung und Datenerfassung in der Fertigung. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP-Protokollstack für die Gebäudeautomation: rein verwaltete Geräteerkennung, Eigenschafts-Lese- und Schreibzugriffe, COV-Änderungsabonnements und Alarmbehandlung; Client und Server in einem, einsetzbar als IoT-Plattformtreiber. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Kompletter LoRaWAN-Netzwerk- und Anwendungsserver in reinem C#: bindet Semtech-Gateways an und übernimmt OTAA-/ABP-Registrierung, Downlink-Planung für Class A/C sowie Datenpersistenz. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Leichtgewichtige IoT-Plattform und Edge-Gateway: sammelt Gerätedaten über NewLife.IoT-Treiber, meldet per HTTP/MQTT nach oben und sendet Steuerbefehle; dient als Grundgerüst für eigene Plattformen. | — |
| **Fahrzeugtelemetrie** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Kompletter JT/T-808-Pfad für Fahrzeugortung und -überwachung: alle drei Protokollversionen 2011/2013/2019 mit über 70 Nachrichtenkörpern sowie TCP-Gateway, Web-Verwaltung und konsumierende Dienste. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T-809-Protokoll für die Kopplung von Transportaufsichtsplattformen: Client und Server für über- und untergeordnete Plattformen, verschlüsselte Verbindungen und Geschäftsnachrichten der drei Versionen 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T-1078-Fahrzeugvideoprotokoll: parst RTP und remuxt zu FLV/fMP4; bietet TCP/UDP-Anbindung, Live-Streaming per HTTP/WebSocket sowie Wiedergabe von Aufzeichnungen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domänenkomponenten** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Open-Source-Bibliothek für Office-Dokumente in .NET: liest und schreibt Excel, Word, PPT, PDF und weitere Formate ohne externe Abhängigkeiten; für KI-gestützte Bearbeitung mit Struktur-Snapshots und Anker-Patches. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Plattformübergreifende Audiobibliothek für .NET: Codecs, DSP, Sprachvorverarbeitung und Container-Lese-/Schreibzugriffe, vorrangig rein verwaltet; die Signalverarbeitungskette lässt sich frei kombinieren. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | .NET-Videobibliothek für IoT-Überwachung und Echtzeit-Streaming: eine Frame-basierte API bündelt Codecs, Container und Streaming-Einspeisung; deckt Szenarien wie ONVIF und GB/T 28181 ab. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Ein IMap-Interface vereint geografische Dienste wie Baidu, AMap, Tencent und Tianditu; eingebaut sind Koordinatenumrechnung und ein Circuit-Breaker für mehrere Schlüssel, sodass ein Anbieterwechsel ohne Codeänderung möglich ist. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4-Zuordnungsdatenbank für den Servereinsatz: offline per speichergemappter binärer Suche ohne Laden der gesamten Tabelle, online optional mit Cache; die Datendatei wird automatisch aktualisiert. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Offline-Bibliothek chinesischer Feiertage für Anwesenheit, Schichtplanung und Abrechnung: enthält Feiertage und Ausgleichstage vergangener Jahre, kann künftige Jahre ableiten und liefert Mondkalender sowie die 24 Solarterme. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Werkzeuge & Produkte** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Plattformübergreifende Offline-Werkzeugkiste für Entwickler und Betrieb: bündelt Codegenerierung, Debuggen von Netzwerk und Industriegeräten, Ver- und Entschlüsselung, reguläre Ausdrücke und Textverarbeitung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliothek zur Steuerung der Ausführungsreihenfolge von xUnit-Tests: Tests laufen in Quellcode-Reihenfolge oder nach Priorität über das TestOrder-Attribut, sodass voneinander abhängige Fälle wie vorgesehen ausgeführt werden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host für Proxyserver: Ein Prozess betreibt gleichzeitig NAT-Portweiterleitung sowie HTTP-Forward- und -Reverse-Proxy; als Systemdienst installierbar, mit Hot Reload der Konfiguration und NativeAOT-Unterstützung. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sofort einsetzbare selbst gehostete Git-Plattform: unterstützt öffentliche und private Repositorys sowie Rechte auf Team- und Personenebene; Code-Browser, Blame-Überprüfung und Betriebsprotokollierung sind integriert. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | .NET-Laufzeitinstaller, der sich aus älteren Hosts starten lässt: wählt je nach System automatisch eine LTS- oder STS-Version und installiert sie still; deckt auch ältere Windows- und Linux-Systeme ab. | — |

> Die Badges zeigen das Haupt-NuGet-Paket jedes Projekts; bei OPC werden UA und DA nebeneinander aufgeführt. Weitere Theme-, Erweiterungs- und Satellitenpakete stehen auf den jeweiligen NuGet-Seiten. Weitere hier nicht aufgeführte Komponenten (Office-Erweiterungen, Protokolltreiber, Themes und mehr) sind in der [NewLifeX-Organisation](https://github.com/NewLifeX) und auf [newlifex.com](https://newlifex.com) zu finden.

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife wurde 2002 gegründet und widmet sich seit mehr als zwei Jahrzehnten dem .NET-, IoT- und KI-Ökosystem. Das Team verantwortet fast 100 Open-Source-Projekte, davon 48 Hauptprojekte in der Ökosystem-Karte. Unser Leitspruch lautet: „Lernen kennt kein Dienstalter – wer es beherrscht, wird zum Lehrmeister“.

Die Open-Source-Projekte decken die Bereiche Energie, Logistik und Paketzustellung, Gesundheitswesen, Automobilelektronik, Industrieautomation, Bildung, grenzüberschreitenden E-Commerce, Unternehmensführung, Internet, Big Data und souveräne IT ab und liefern für diese Branchen integrierte Hard- und Softwarelösungen.

Die Open-Source-Komponenten wurden auf NuGet insgesamt <!--nuget-total:start-->6.97M<!--nuget-total:end--> Mal heruntergeladen (gesamtes Ökosystem, Stand 2026-12).

Website: https://newlifex.com · Open-Source-Organisation: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat-Offizieller Account: 智能大石头 (zum Folgen scannen)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lizenz
MIT; behalten Sie den Urheberrechtshinweis bei, dann können Sie es frei in kommerziellen / Open-Source-Projekten verwenden.

---

