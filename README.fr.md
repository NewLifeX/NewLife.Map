# NewLife.Map - Bibliothèque de cartes unifiée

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> Cette traduction peut être en retard sur la [version anglaise](README.md), qui fait référence.

NewLife.Map est une bibliothèque de composants cartographiques qui unifie Baidu, AMap, Tencent, Tianditu et la plateforme d'API cartographique d'entreprise derrière une interface unique. Elle masque les différences entre fournisseurs et fournit le géocodage, le géocodage inverse, le calcul de distance, la conversion de coordonnées et le disjoncteur multi-clés.

Source : https://github.com/NewLifeX/NewLife.Map  
NuGet : `NewLife.Map`  

## Organisation du dépôt
| Projet | Rôle | Description |
| ---- | ---- | ---- |
| `NewLife.Map` | Bibliothèque de composants cartographiques (package NuGet) | Interface `IMap` unifiée + adaptateurs multi-fournisseurs + conversion de coordonnées + disjoncteur de clés |
| `MapApi` | Plateforme d'API cartographique d'entreprise (service web) | Agrégation multi-fournisseurs + cache GeoHash multiniveau + backend d'administration Cube |
| `XUnitTest` | Tests unitaires | Tests de géocodage / géocodage inverse / distance / conversion de coordonnées par fournisseur (les cas d'intégration avec les services réels sont ignorés par défaut) |

## Documentation
- [Exigences](Doc/需求文档.md) — vision, objectifs clés, exigences fonctionnelles, liste des reports
- [Liste des fonctionnalités](Doc/功能清单.md) — codes de module/fonction avec suivi tridimensionnel (implémentation/tests/commentaires)
- [Architecture](Doc/架构设计.md) — couches, composants, flux clés et décisions de conception
- [Analyse concurrentielle](Doc/竞品分析.md) — matrice comparative et analyse des écarts face à Geocoding.net / ProjNET / les wrappers nationaux mono-fournisseur

## Fonctionnalités
- Interface `IMap` unifiée qui masque les différences entre Baidu / AMap / Tencent / Tianditu / l'auto-hébergement d'entreprise (NewLifeMap) ; changer de fournisseur ne nécessite aucune modification de code
- Géocodage (adresse → coordonnées) / géocodage inverse (coordonnées → adresse), avec fusion automatique des informations sémantiques des POI pour compléter les composants d'adresse
- Distance d'itinéraire / temps de conduite, avec les paramètres de stratégie propres à chaque fournisseur abstraits
- Requêtes de divisions administratives (AMap / Tencent), recherche de POI / de zones (Baidu / Tianditu), localisation par IP (Baidu / Tencent / résolution en ligne de la plateforme)
- Conversion de systèmes de coordonnées : formules hors ligne intégrées pour WGS84 / GCJ02 / BD09 + conversion par lots en ligne du fournisseur (le mapping from/to spécifique à Baidu est encapsulé)
- Rotation de plusieurs clés avec disjoncteur automatique + rétablissement programmé ; qu'une clé soit limitée ou bannie n'affecte pas la disponibilité globale
- Limitation de débit par token bucket via `MaxQps` et statistiques de requêtes (total / taux de réussite / latence moyenne), évitant qu'une clé soit bannie par des requêtes à haute fréquence
- Levée d'exception facultative via `ThrowException`, facilitant un traitement unifié dans les couches supérieures
- Plusieurs frameworks cibles : net45 / net461 / netstandard2.0 / netstandard2.1 (compatible avec les projets hérités et le .NET moderne)
- Signé avec un nom fort, adapté à la réflexion et aux systèmes de plugins
- Localisation à l'exécution intégrée : 11 langues avec l'anglais comme source et repli ; les messages d'exception, les journaux et les métadonnées d'assembly sont traduits via des tables de langues compilées
- Intégration du registre Stardust : le fournisseur `NewLifeMap` découvre automatiquement les adresses des serveurs, permettant un basculement transparent entre plusieurs instances / déploiements bleu-vert

## Installation
```bash
# Stable
dotnet add package NewLife.Map
# Aperçu (basé sur la date)
dotnet add package NewLife.Map --prerelease
```

## Démarrage rapide
```csharp
using NewLife.Map;
using NewLife.Data;

// Choisissez un fournisseur concret (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // Séparez plusieurs clés par des virgules

// 1. Géocodage direct : adresse -> coordonnées
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. Géocodage inverse : coordonnées -> adresse
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. Distance (conduite)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. Conversion de coordonnées (formules hors ligne)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> Les coordonnées doivent être des coordonnées sphériques (longitude/latitude) ; la sortie est un point dans le système de coordonnées BD09.

## Création dynamique via la fabrique
```csharp
var m1 = Map.Create("Baidu");           // Correspond automatiquement au suffixe *Map
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// Ou créer via l'énumération
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey` est défini après l'instanciation ; plusieurs clés sont séparées par des virgules et alternées en interne.

## Fournisseurs de cartes
| Fournisseur | Classe | Capacités principales | Remarques |
| ------ | ---- | -------- | ---- |
| Cartes Baidu | `BaiduMap` | Géocodage / géocodage inverse / distance / recherche de POI / localisation IP / conversion de coordonnées (en ligne + hors ligne) | `KeyName=ak` |
| AMap | `AMap` | Géocodage / géocodage inverse / distance / divisions administratives | `KeyName=key` |
| Cartes Tencent | `WeMap` | Géocodage / géocodage inverse / distance / localisation IP / divisions administratives | `KeyName=key` |
| Tianditu | `TianDiTu` | Géocodage / géocodage inverse / distance (avec points de passage) / recherche de POI | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | Géocodage / géocodage inverse (open source, gratuit, sans clé, WGS84) | Aucune clé requise |
| Plateforme NewLife Map | `NewLifeMap` | API d'agrégation d'entreprise (se connecte à la plateforme MapApi) | Découverte de services via Stardust |

> Pour ajouter un fournisseur, consultez « Étendre un nouveau fournisseur de cartes » ci-dessous et suivez le modèle AMap/BaiduMap.

## Conversion des systèmes de coordonnées
| Nom | Description | Fournisseurs courants |
| ---- | -------- | ---- |
| WGS84 | Norme GPS internationale | Positionnement brut des appareils |
| GCJ02 | Décalage appliqué par le Bureau national de topographie et de cartographie | AMap / Tencent / la plupart des cartes en ligne chinoises |
| BD09 | Décalage Baidu | Baidu |

```csharp
// Conversion par formule hors ligne, sans consommer de quota fournisseur
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Conversion par lots en ligne de Baidu, les indices from/to sont déjà encapsulés
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## Rotation des AppKey multiples et disjoncteur
- Passez `AppKey="k1,k2,k3"` ; chaque requête incrémente un index et prend le reste pour alterner
- Lorsqu'une réponse correspond à des mots-clés d'invalidation (tels que `TOO_FREQUENT` / `LIMIT` / `INVALID`), `RemoveKey()` est appelé pour retirer temporairement cette clé
- Les clés retirées entrent dans `_pendingKeys` et sont balayées par un minuteur `TimerX`, puis rétablies automatiquement à échéance
- Politique de temps de rétablissement : actuellement fournie par l'appelant (par exemple 1 heure)

## Plateforme d'agrégation NewLifeMap
`NewLifeMap` pointe vers la plateforme intégrée `MapApi` d'API cartographique d'entreprise. La plateforme agrège plusieurs fournisseurs et met en cache les résultats, afin que les clients n'aient pas à connaître les différences sous-jacentes.

```csharp
// Option 1 : spécifier directement le serveur
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// Option 2 : injection de dépendances + résolution automatique des adresses via le registre Stardust
services.AddSingleton<IMap, NewLifeMap>();
// Le constructeur NewLifeMap(IServiceProvider) essaie : IRegistry -> StarFactory
```

- L'`ApiHttpClient` lié met automatiquement à jour la liste des adresses de serveurs, permettant un basculement transparent lors des déploiements MapApi à plusieurs répliques / bleu-vert
- La plateforme expose les points de terminaison unifiés `GET /Map/Geo`, `/Map/ReverseGeo` (géocodage inverse), `/Map/GeoAddress` (géocodage direct) et `/Map/Distance` (distance) ; un cache GeoHash à quatre niveaux (6–9 caractères) réduit les appels aux fournisseurs

## Gestion des erreurs
- Par défaut : une réponse non réussie ne lève pas d'exception ; la méthode renvoie `null`
- Avec `map.ThrowException = true;`, une `Exception` est levée pour une capture unifiée dans la couche externe
- Informations de débogage de la dernière requête : `LastUrl` / `LastString` / `LastResult` / `LastKey`

## Aperçu de l'API
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
Extensions (spécifiques au fournisseur) :
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // Recherche POI / zone de BaiduMap / Tianditu
Task<IList<GeoArea>> GetAreaAsync(...);       // Divisions administratives d'AMap
Task<IDictionary<string, object?>> IpLocationAsync(...); // Localisation IP de BaiduMap / WeMap
```

## Étendre un nouveau fournisseur de cartes
1. Créez une classe `XXXMap : Map, IMap`
2. Définissez `Server` / `KeyName`
3. Remplacez `InvokeAsync<T>` pour analyser la structure de réponse unifiée et les codes d'erreur du fournisseur
4. Implémentez `GetGeoAsync` / `GetReverseGeoAsync` / les autres capacités requises
5. S'il existe des signaux propres au fournisseur de limitation de débit / d'invalidation, remplacez `IsValidKey` pour retourner true et déclencher le retrait temporaire
6. Enregistrez-le dans le constructeur statique de `MapFactory` avec `Register<XXXMap>(MapKinds.XXX)`
7. Soumettez des tests unitaires couvrant les fonctionnalités principales et les cas limites

## Tests unitaires
Le dépôt contient le projet `XUnitTest` ; la solution est `NewLife.Map.slnx` (nouveau format XML de VS 2026 / .NET 10) :
- Par défaut, il exécute des **tests déterministes** : 84 cas ; un service stub HTTP local couvre la construction d'URL et l'analyse des réponses de chaque fournisseur ; l'exécution prend environ 0,4 à 1 seconde et fonctionne de manière fiable sur tous les RID (y compris la CI)
- Les tests en ligne avec de vrais fournisseurs / OSM / la plateforme sont marqués `Category=Integration` et **ignorés par défaut** via `IntegrationFact` ; « Exécuter tout » dans l'Explorateur de tests VS se comporte comme `dotnet test`
- Pour activer les tests d'intégration : définissez d'abord la variable d'environnement `NEWLIFE_MAP_INTEGRATION=1`, puis exécutez avec `--filter "Category=Integration"`
- Conservez les vraies clés dans des secrets utilisateur locaux ou des variables d'environnement ; ne les validez jamais dans le dépôt

Exécution (Windows PowerShell) :
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # Facultatif : intégration en environnement réel
```

## Compilation
```bash
dotnet build -c Release
```
La sortie (build multi-frameworks) se trouve dans `Bin/`.

## Tests de compatibilité (CI)
Déclenchés à chaque push / PR, couvrant les principaux RID :
- Matrice de tests unitaires : win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch, émulation QEMU + SDK .NET Loongson, voir `test.yml`)
- Matrice de tests de fumée NativeAOT : les mêmes quatre RID (projet `AotSmoke`, 19 scénarios), voir `aot.yml`

## Feuille de route / TODO
> Tout terminé le 2026-08-04 : limitation de débit concurrente (MAP-12), métriques d'échec (MAP-13), comparaison de performances (MAP-14)

## Gestion des versions
Version majeure = changements de compatibilité ; version mineure = nouvelles fonctionnalités ; révision = correctifs / optimisations. `VersionSuffix` contient une date pour identifier facilement la build.

## Contribution
Les issues / PR sont les bienvenues : bogues, optimisations de performances, prise en charge de nouvelles cartes, documentation et tests. Avant de soumettre, veuillez lire `.github/copilot-instructions.md` afin de conserver un style de code cohérent.

## Carte de l'écosystème

L'écosystème NewLife est organisé en couches selon les dépendances ; chaque projet est versionné et publié indépendamment. La carte ci-dessous est reprise à l'identique dans tous les dépôts NewLife ; chaque projet renvoie à son dépôt de code et au paquet NuGet correspondant.

| Projet | Rôle | Téléchargements |
| --- | --- | --- |
| **Fondation** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Bibliothèque centrale de l'écosystème NewLife : fournit de manière unifiée journalisation, configuration, cache, réseau, sérialisation, ordonnancement et traçage APM, avec de hautes performances et des allocations réduites. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Intergiciel de données .NET hautes performances : compatible avec des dizaines de bases de données, il gère des tables uniques de dizaines de milliards de lignes grâce à ses caches multiniveaux, à son partitionnement automatique des tables et des bases et à ses requêtes fortement typées. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Bibliothèque de communication réseau .NET hautes performances : prend en charge les protocoles TCP/UDP et SRMP, avec des mesures sur une seule machine de 1,77 million de paquets par seconde (pps) et de 4 millions de connexions persistantes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unifié de communication à distance pour .NET : transporte RPC, diffusion en flux continu, transmission de commandes aux appareils et mises à jour automatiques via SRMP, HTTP et WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de services multiplateforme pour applications .NET de longue durée : installe un programme comme service système et gère de manière unifiée son démarrage, son arrêt, sa supervision, son redémarrage et sa récupération automatique. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Collection de modèles dotnet new pour les projets NewLife : couvre les back-offices d'administration, WebApi, la couche de données, les tâches en arrière-plan, les démons système et les services réseau. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Stockage de données et messagerie** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET hautes performances : latence de l'ordre de la microseconde, pool de connexions et files de messages intégrés ; compatible avec les services Redis d'Alibaba Cloud, de Tencent Cloud et de Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET entièrement managé : prend en charge les protocoles Remoting et gRPC, sans aucune dépendance tierce, et est compatible avec Apache RocketMQ ainsi qu'avec plusieurs services de messagerie cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implémentation du protocole MQTT sans dépendance tierce : le même paquet fournit client et broker, couvre les versions 3.1 à 5.0 et intègre clustering, pontage et moteur de règles. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de données hybride en C# pur : fonctionne en mode embarqué ou en réseau ; un même moteur réunit données relationnelles, séries temporelles, files de messages et stockage clé-valeur, et la copie du dossier suffit pour la sauvegarde et la migration. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pilote ADO.NET MySQL en C# pur et sans dépendance tierce : les écritures groupées en pipeline et l'asynchronisme de bout en bout améliorent le débit ; compatible avec XCode et EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pilote ADO.NET TDengine en C# pur : choisit automatiquement REST, WebSocket ou RPC natif selon l'adresse ; les deux premiers ne nécessitent aucune bibliothèque native locale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pilote ADO.NET en C# pur et sans dépendance tierce : un seul paquet compatible avec PrestoDB et Trino, adapté en priorité à XCode et prenant en charge EF Core/EF6 en lecture seule. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web et systèmes distribués** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastructure de développement rapide de back-offices pour .NET : il suffit de définir une entité pour obtenir un back-office doté de permissions utilisateurs et d'une API standard, avec SSO, serveur OAuth et gestion multi-locataires intégrés. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Habillage front-end Vue 3 + Element Plus pour Cube : une fois les contrôleurs et les métadonnées de champs définis côté backend, les pages CRUD sont directement utilisables ; prend en charge les surcharges locales et l'assemblage en micro-frontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Habillage front-end React 19 + Ant Design 6 pour Cube : génère listes et formulaires à partir des métadonnées de champs du backend ; associé à NewLife.Cube, il suffit d'ajouter les paquets pour obtenir un back-office complet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Réunit en une seule plateforme l'enregistrement et la découverte de services, la configuration, la supervision, la publication et la passerelle pour applications distribuées ; deux lignes de code dans l'application et un agent installé sur chaque nœud suffisent pour l'intégrer. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plateforme de planification de tâches distribuées et de calcul de données en temps réel, 100 % .NET : découpe les tâches volumineuses en partitions parallèles et réessaie automatiquement en cas d'échec ; côté métier, il suffit d'écrire un seul Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaces et vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Bibliothèque de base d'IA open source pour .NET : l'interface unifiée IChatClient connecte 47 fournisseurs de modèles et fournit appels de fonctions, MCP, multimodalité et capacités multi-agents. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Système de chat Web standard open source et passerelle d'IA basés sur NewLife.AI : ils gèrent les dialogues multi-modèles ainsi que les compétences et la consommation, et peuvent être déployés de façon autonome ou intégrés à ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Bibliothèque fondamentale d'imagerie .NET entièrement managée : encodage et décodage de nombreux formats, traitement des pixels et rendu 2D sans composants graphiques système ; prend en charge NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework d'interface multiplateforme pour les HMI industriels, les tableaux de bord de supervision et la bureautique souveraine : entièrement managé, il fournit un arbre d'interface, la disposition, les styles et le routage des entrées, en privilégiant les ponts natifs et en se rabattant sur son propre rendu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliothèque de compréhension visuelle pour .NET : convertit les pixels en résultats de texte, de codes-barres, d'objets et de visages, consultables et exploitables pour la décision, avec des moteurs de reconnaissance interchangeables. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Bibliothèque d'apprentissage automatique pour .NET dédiée aux données tabulaires et aux flux : transforme une table métier en modèle déployable en quatre étapes (extraction, entraînement, sauvegarde et prédiction) et réutilise des modèles entraînés ailleurs grâce à ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie et IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Bibliothèque standard pour l'IoT : définit des interfaces de pilotes, un modèle d'appareils et des contrats de transport unifiés, découple les plateformes IoT des pilotes matériels et fournit des pilotes génériques pour le port série, TCP, HTTP, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Bibliothèque du protocole Modbus pour les environnements industriels : rôles maître et esclave, 19 codes de fonction et transports TCP/UDP/RTU/ASCII pris en charge, avec fusion des adresses contiguës pour des acquisitions par lots. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Bibliothèque du protocole Siemens S7 : accès entièrement managé aux séries S7-200 à S7-1500, lecture et écriture des blocs DB et des zones d'entrées/sorties, simulateur d'automate programmable (PLC) intégré et utilisation possible comme pilote IoT standard. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Bibliothèque de protocoles pour les automates programmables Omron : FINS/TCP, FINS/UDP et HostLink couvrent les modèles Ethernet et série ; lecture et écriture des zones mémoire et supervision des équipements sans aucune dépendance tierce. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Bibliothèque de communication pour les automates programmables Mitsubishi : FxLinks en série et trames Ethernet MC et SLMP couvrent les séries FX, Q, iQ-R, etc. ; entièrement managée et sans dépendance à une bibliothèque à licence commerciale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pilote de communication pour automates programmables Schneider : s'appuie sur Modbus TCP pour interpréter les adresses natives %MW, %M, %I, %QW, etc. ; la lecture et l'écriture par tags ainsi que la conversion automatique des types masquent les détails du protocole. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Pilotes pour les protocoles OPC UA et OPC DA : unifient les deux types de serveurs OPC derrière une interface de lecture et d'écriture de points IoT, avec un code de qualité et un horodatage dans les résultats ; destinés au contrôle des procédés et à la collecte dans l'industrie manufacturière. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pile de protocoles BACnet/IP pour l'automatisation des bâtiments : implémentation entièrement managée de la découverte d'équipements, de la lecture et de l'écriture de propriétés, de l'abonnement aux changements de valeur (COV) et du traitement des alarmes ; rôles client et serveur disponibles, utilisable comme pilote de plateforme IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pile LoRaWAN complète, du serveur réseau au serveur applicatif : implémentée en C# pur, elle se connecte aux passerelles Semtech et assure l'activation OTAA/ABP, l'ordonnancement descendant de classe A/C et la persistance des données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plateforme IoT légère et passerelle de périphérie : collecte les données des équipements côté sud via les pilotes NewLife.IoT, les remonte et envoie les commandes côté nord via HTTP/MQTT ; peut servir de base à une plateforme personnalisée. | — |
| **Télématique embarquée** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Chaîne complète de localisation et de supervision de véhicules JT/T 808 : couvre les trois versions 2011/2013/2019 du protocole et plus de 70 corps de messages, avec passerelle TCP, administration Web et services de consommation des messages. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocole d'interconnexion des plateformes JT/T 809 : fournit les rôles client et serveur pour les plateformes de supervision des transports de niveaux supérieur et inférieur, avec chiffrement des liaisons et prise en charge des messages métier des versions 2011, 2013 et 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocole de vidéo embarquée JT/T 1078 : analyse les flux RTP et les réencapsule en FLV/fMP4 ; fournit l'accès TCP/UDP, la diffusion en direct via HTTP/WebSocket et la lecture des enregistrements vidéo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Composants métier** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Bibliothèque open source de documents bureautiques pour .NET : lit et écrit de manière unifiée les formats Excel, Word, PPT, PDF, etc., sans aucune dépendance externe ; fournit à l'édition assistée par IA des instantanés de structure et des correctifs par points d'ancrage. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Bibliothèque de traitement audio multiplateforme pour .NET : privilégie une implémentation entièrement managée pour l'encodage et le décodage, le DSP, le prétraitement vocal, ainsi que la lecture et l'écriture de conteneurs ; la chaîne de signal est librement composable. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Bibliothèque vidéo .NET pour la surveillance IoT et la diffusion multimédia en temps réel : organise l'encodage et le décodage, les conteneurs et la diffusion de flux via une API au niveau des images ; couvre des scénarios vidéo comme ONVIF, GB/T 28181, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | L'interface IMap unifie les services géographiques Baidu, AMap, Tencent, Tianditu, etc., avec conversion des coordonnées et disjoncteur multi-clés intégrés ; changer de fournisseur ne nécessite aucune modification du code métier. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Base de localisation d'adresses IPv4 côté serveur : la recherche dichotomique hors ligne sur un fichier mappé en mémoire évite de charger toute la table ; recherche en ligne optionnelle avec cache et mise à jour automatique du fichier de données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Bibliothèque hors ligne des jours fériés chinois pour le suivi des présences, la planification des équipes et la facturation : intègre les congés et les jours de compensation des années écoulées, peut calculer les années futures et inclut le calendrier lunaire ainsi que les vingt-quatre termes solaires. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Outils et produits** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Boîte à outils hors ligne multiplateforme pour les développeurs et les équipes d'exploitation : génération de code, débogage des réseaux et des équipements industriels, chiffrement et déchiffrement, expressions régulières et traitement de texte, entre autres. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliothèque de contrôle de l'ordre d'exécution des tests xUnit : permet de suivre l'ordre du code source ou de définir une priorité avec l'attribut TestOrder, afin que les tests qui dépendent les uns des autres s'exécutent dans l'ordre prévu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Hôte de serveurs proxy : héberge dans un seul processus la redirection de ports NAT ainsi que les proxies HTTP direct et inverse ; installable comme service système, avec rechargement à chaud de la configuration et prise en charge de NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plateforme Git auto-hébergée prête à l'emploi : dépôts publics et privés, permissions à deux niveaux (équipe et individu), navigation dans le code, revue Blame et audit des opérations intégrés. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Programme d'installation du runtime .NET capable de démarrer depuis un hôte plus ancien : choisit automatiquement la version LTS ou STS adaptée au système et l'installe en mode silencieux, y compris sur les anciennes versions de Windows et sous Linux. | — |

> Les badges correspondent au paquet NuGet principal de chaque projet ; pour OPC, les deux paquets UA et DA sont affichés côte à côte. Les autres paquets de thèmes, d'extensions et satellites sont répertoriés sur leurs pages NuGet. Les autres composants absents du tableau (extensions Office, pilotes de protocoles, habillages, etc.) sont disponibles dans l'[organisation NewLifeX](https://github.com/NewLifeX) et sur [newlifex.com](https://newlifex.com).

## Équipe

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife a été fondée en 2002. Depuis plus de vingt ans, l'équipe se consacre à l'écosystème technologique .NET, à l'IoT et à l'IA, et pilote près d'une centaine de projets open source, dont 48 projets principaux recensés dans la carte de l'écosystème. Sa devise : « l'apprentissage ne connaît pas l'ancienneté ; celui qui maîtrise devient maître ».

Les projets open source couvrent l'énergie, la logistique et la livraison express, la santé, l'électronique automobile, le contrôle industriel, l'éducation, le commerce électronique transfrontalier, la gestion d'entreprise, l'Internet, le big data et l'informatique souveraine, entre autres secteurs. Ils fournissent à ces industries des solutions matérielles et logicielles intégrées.

Les composants open source cumulent <!--nuget-total:start-->6.97M<!--nuget-total:end--> téléchargements sur NuGet (ensemble de l'écosystème, chiffres arrêtés en 2026-12).

Site web : https://newlifex.com · Organisation open source : https://github.com/NewLifeX · NuGet : https://www.nuget.org/profiles/newlife

<details>
<summary>Compte officiel WeChat : 智能大石头 (scannez pour suivre)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licence
MIT ; conservez la mention de copyright et vous êtes libre de l'utiliser dans des projets commerciaux / open source.

---

