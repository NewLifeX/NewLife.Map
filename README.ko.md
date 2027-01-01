# NewLife.Map - 통합 지도 구성 요소 라이브러리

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [العربية](README.ar.md)
<!-- lang:end -->

> 이 번역은 [영어 버전](README.md)보다 늦을 수 있으며, 영어 버전을 기준으로 합니다.

NewLife.Map은 Baidu, AMap, Tencent, Tianditu 및 기업용 지도 API 플랫폼을 하나의 인터페이스 뒤로 통합한 지도 구성 요소 라이브러리입니다. 공급자 간 차이를 숨기고 지오코딩, 역지오코딩, 거리 계산, 좌표 변환, 다중 키 회로 차단 기능을 제공합니다.

소스: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## 저장소 구성
| 프로젝트 | 역할 | 설명 |
| ---- | ---- | ---- |
| `NewLife.Map` | 지도 구성 요소 라이브러리(NuGet 패키지) | 통합 `IMap` 인터페이스 + 다중 공급자 어댑터 + 좌표 변환 + 키 회로 차단 |
| `MapApi` | 기업용 지도 API 플랫폼(웹 서비스) | 다중 공급자 집계 + 다단계 GeoHash 캐시 + Cube 관리 백엔드 |
| `XUnitTest` | 단위 테스트 | 공급자별 지오코딩/역지오코딩/거리/좌표 변환 테스트(실제 서비스 연동 사례는 기본적으로 건너뜀) |

## 문서
- [요구 사항](Doc/需求文档.md) — 비전, 핵심 목표, 기능 요구 사항, 보류 목록
- [기능 목록](Doc/功能清单.md) — 구현/테스트/주석 3차원 상태 추적이 포함된 모듈/기능 코드
- [아키텍처](Doc/架构设计.md) — 계층, 구성 요소, 핵심 흐름, 설계 결정
- [경쟁 분석](Doc/竞品分析.md) — Geocoding.net / ProjNET / 국내 단일 공급자 래퍼와의 비교 매트릭스 및 격차 분석

## 기능
- Baidu / AMap / Tencent / Tianditu / 기업 자체 호스팅(NewLifeMap) 간 차이를 숨기는 통합 `IMap` 인터페이스. 공급자를 바꿔도 코드 변경이 필요 없습니다
- 지오코딩(주소 → 좌표) / 역지오코딩(좌표 → 주소). POI 의미 정보를 자동으로 병합하여 주소 구성 요소를 보완합니다
- 경로 거리 / 주행 시간. 공급자별 전략 매개변수는 추상화되어 있습니다
- 행정 구역 조회(AMap / Tencent), POI / 지역 검색(Baidu / Tianditu), IP 위치 조회(Baidu / Tencent / 플랫폼 온라인 해석)
- 좌표계 변환: WGS84 / GCJ02 / BD09 오프라인 공식 내장 + 공급자 온라인 일괄 변환(Baidu 고유의 from/to 매핑은 캡슐화됨)
- 다중 키 순환과 자동 회로 차단 + 예약 복구. 단일 키가 속도 제한이나 차단을 받아도 전체 가용성에는 영향을 주지 않습니다
- `MaxQps`를 통한 토큰 버킷 속도 제한과 요청 통계(전체/성공률/평균 지연). 단일 키가 고빈도 요청으로 차단되는 것을 방지합니다
- `ThrowException`으로 예외 발생을 선택할 수 있어 상위 계층에서 통합 처리하기 쉽습니다
- 다중 대상 프레임워크: net45 / net461 / netstandard2.0 / netstandard2.1(레거시 프로젝트와 최신 .NET 모두 호환)
- 강력한 이름으로 서명되어 리플렉션과 플러그인 시스템에 적합합니다
- 내장 런타임 지역화: 영어를 원문 및 대체로 하는 11개 언어 지원. 예외 메시지, 로그, 어셈블리 메타데이터는 컴파일 타임 언어 표로 번역됩니다
- Stardust 레지스트리 통합: `NewLifeMap` 공급자가 서버 주소를 자동으로 검색하므로 다중 인스턴스 / 블루-그린 배포에서도 원활하게 전환됩니다

## 설치
```bash
# 안정 버전
dotnet add package NewLife.Map
# 미리 보기(날짜 기반)
dotnet add package NewLife.Map --prerelease
```

## 빠른 시작
```csharp
using NewLife.Map;
using NewLife.Data;

// 구체적인 지도 공급자 선택(BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // 여러 키는 쉼표로 구분

// 1. 정방향 지오코딩: 주소 -> 좌표
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. 역지오코딩: 좌표 -> 주소
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. 거리(주행)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. 좌표 변환(오프라인 공식)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> 좌표는 구면 좌표(경도/위도)를 사용해야 하며, 출력은 BD09 좌표계의 점입니다.

## 팩터리를 통한 동적 생성
```csharp
var m1 = Map.Create("Baidu");           // *Map 접미사를 자동으로 매칭
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// 열거형으로 생성할 수도 있습니다
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> `AppKey`는 인스턴스 생성 후 설정하며, 여러 키는 쉼표로 구분되어 내부에서 순환됩니다.

## 지도 공급자
| 공급자 | 클래스 | 주요 기능 | 비고 |
| ------ | ---- | -------- | ---- |
| Baidu 지도 | `BaiduMap` | 지오코딩 / 역지오코딩 / 거리 / POI 검색 / IP 위치 / 좌표 변환(온라인 + 오프라인) | `KeyName=ak` |
| AMap | `AMap` | 지오코딩 / 역지오코딩 / 거리 / 행정 구역 | `KeyName=key` |
| Tencent 지도 | `WeMap` | 지오코딩 / 역지오코딩 / 거리 / IP 위치 / 행정 구역 | `KeyName=key` |
| Tianditu | `TianDiTu` | 지오코딩 / 역지오코딩 / 거리(경유지 지원) / POI 검색 | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | 지오코딩 / 역지오코딩(오픈 소스, 무료, 키 불필요, WGS84) | 키 불필요 |
| NewLife Map 플랫폼 | `NewLifeMap` | 기업용 집계 API(MapApi 플랫폼에 연결) | Stardust를 통한 서비스 검색 |

> 공급자를 추가하려면 아래의 "새 지도 공급자 확장"을 참고하고 AMap/BaiduMap 패턴을 따르세요.

## 좌표계 변환
| 이름 | 설명 | 일반적인 공급자 |
| ---- | -------- | ---- |
| WGS84 | 국제 GPS 표준 | 기기 원시 측위 |
| GCJ02 | 국가측량제도국이 적용한 오프셋 | AMap / Tencent / 대부분의 중국 온라인 지도 |
| BD09 | Baidu 오프셋 | Baidu |

```csharp
// 오프라인 공식 변환, 공급자 할당량을 소비하지 않음
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// Baidu 온라인 일괄 변환, from/to 인덱스 값은 이미 캡슐화됨
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## AppKey 다중 키 순환과 회로 차단
- `AppKey="k1,k2,k3"`를 전달하면 요청마다 인덱스를 증가시켜 나머지 연산으로 순환합니다
- 응답이 무효 키워드(`TOO_FREQUENT` / `LIMIT` / `INVALID` 등)와 일치하면 `RemoveKey()`를 호출하여 해당 키를 일시적으로 비활성화합니다
- 비활성화된 키는 `_pendingKeys`에 들어가고 `TimerX` 타이머가 검사하여 만료 시 자동으로 복구합니다
- 복구 시간 정책: 현재 호출자가 지정합니다(예: 1시간)

## NewLifeMap 집계 플랫폼
`NewLifeMap`은 내장된 `MapApi` 기업용 지도 API 플랫폼을 가리킵니다. 플랫폼은 여러 공급자를 집계하고 결과를 캐시하므로 클라이언트는 하위 차이를 알 필요가 없습니다.

```csharp
// 방법 1: 서버 주소를 직접 지정
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// 방법 2: 종속성 주입 + Stardust 레지스트리를 통한 주소 자동 확인
services.AddSingleton<IMap, NewLifeMap>();
// NewLifeMap(IServiceProvider) 생성자는 IRegistry -> StarFactory 순으로 시도합니다
```

- 바인딩된 `ApiHttpClient`가 서버 주소 목록을 자동으로 갱신하므로 MapApi 다중 복제본 / 블루-그린 배포 시 원활하게 전환됩니다
- 플랫폼은 `GET /Map/Geo`, `/Map/ReverseGeo`(역지오코딩), `/Map/GeoAddress`(정방향 지오코딩), `/Map/Distance`(거리) 통합 엔드포인트를 제공하며, 6~9자 4단계 GeoHash 캐시로 공급자 호출을 줄입니다

## 오류 처리
- 기본: 실패 응답은 예외를 발생시키지 않고 메서드가 `null`을 반환합니다
- `map.ThrowException = true;`를 설정하면 `Exception`이 발생하여 상위 계층에서 통합적으로 처리할 수 있습니다
- 마지막 요청의 디버그 정보: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## API 개요
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
확장(공급자별):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // BaiduMap / Tianditu POI / 지역 검색
Task<IList<GeoArea>> GetAreaAsync(...);       // AMap 행정 구역
Task<IDictionary<string, object?>> IpLocationAsync(...); // BaiduMap / WeMap IP 위치
```

## 새 지도 공급자 확장
1. `XXXMap : Map, IMap` 클래스를 만듭니다
2. `Server` / `KeyName`을 설정합니다
3. `InvokeAsync<T>`를 재정의하여 공급자의 통합 응답 구조와 오류 코드를 분석합니다
4. `GetGeoAsync` / `GetReverseGeoAsync` / 기타 필요한 기능을 구현합니다
5. 공급자 고유의 속도 제한 / 무효화 신호가 있으면 `IsValidKey`를 재정의하여 true를 반환하고 일시 비활성화를 트리거합니다
6. `MapFactory` 정적 생성자에서 `Register<XXXMap>(MapKinds.XXX)`로 등록합니다
7. 주요 기능과 경계 사례를 다루는 단위 테스트를 제출합니다

## 단위 테스트
저장소에는 `XUnitTest` 프로젝트가 포함되어 있으며, 솔루션은 `NewLife.Map.slnx`(VS 2026 / .NET 10의 새로운 XML 형식)입니다:
- 기본적으로 **결정적 테스트**를 실행합니다: 84개 사례. 로컬 HTTP 스텁 서비스가 각 공급자의 URL 구성과 응답 분석을 다루며, 실행 시간은 약 0.4~1초이고 모든 RID(CI 포함)에서 안정적으로 실행됩니다
- 실제 공급자 / OSM / 플랫폼 온라인 테스트는 `Category=Integration`으로 표시되며 `IntegrationFact`를 통해 **기본적으로 건너뜁니다**. VS 테스트 탐색기의 "모두 실행"도 `dotnet test`와 동일하게 동작합니다
- 통합 테스트를 활성화하려면 먼저 환경 변수 `NEWLIFE_MAP_INTEGRATION=1`을 설정한 후 `--filter "Category=Integration"`으로 실행합니다
- 실제 키는 로컬 사용자 비밀이나 환경 변수에 보관하고 절대 저장소에 커밋하지 마세요

실행(Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # 선택 사항: 실제 환경 통합
```

## 빌드
```bash
dotnet build -c Release
```
출력(다중 프레임워크 빌드)은 `Bin/`에 있습니다.

## 호환성 테스트(CI)
push / PR 시 트리거되며 주요 RID를 다룹니다:
- 단위 테스트 매트릭스: win-x64 / linux-x64 / linux-arm64 / linux-la64(LoongArch, QEMU 에뮬레이션 + Loongson .NET SDK, `test.yml` 참조)
- NativeAOT 스모크 매트릭스: 동일한 4개 RID(`AotSmoke` 프로젝트, 19개 시나리오), `aot.yml` 참조

## 로드맵 / TODO
> 2026-08-04에 모두 완료: 동시 속도 제한(MAP-12), 장애 통계(MAP-13), 벤치마크 비교(MAP-14)

## 버전 정책
주 버전 = 호환성 변경, 부 버전 = 새 기능, 수정 버전 = 수정 / 최적화. `VersionSuffix`에 날짜가 포함되어 빌드를 쉽게 식별할 수 있습니다.

## 기여
이슈 / PR을 환영합니다: 버그, 성능 최적화, 더 많은 지도 지원, 문서 및 테스트. 제출 전에 `.github/copilot-instructions.md`를 읽어 코드 스타일을 일관되게 유지해 주세요.

## 생태계 지도

NewLife 생태계는 의존 관계에 따라 계층이 나뉘며, 각 프로젝트는 버전과 릴리스를 독립적으로 관리합니다. 아래 지도는 모든 NewLife 저장소에서 글자까지 동일하게 유지되며, 각 프로젝트는 코드 저장소와 해당 NuGet 패키지로 연결됩니다.

| 프로젝트 | 한 줄 소개 | 다운로드 |
| --- | --- | --- |
| **기반 계층** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | NewLife 생태계의 기반 핵심 라이브러리: 로깅, 구성, 캐시, 네트워크, 직렬화, 예약 스케줄링과 APM 추적을 한데 모아 제공하며, 높은 성능과 적은 메모리 할당을 함께 지향합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 고성능 .NET 데이터 미들웨어: 다단계 캐시, 자동 테이블·데이터베이스 분할과 강력한 형식의 쿼리로 수백억 건 규모의 단일 테이블을 뒷받침하며 수십 종의 데이터베이스와 호환됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 고성능 .NET 네트워크 통신 라이브러리로 TCP/UDP와 SRMP 프로토콜을 지원하며, 단일 장비에서 177만 pps와 400만 개의 장기 연결을 실측했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 통합 .NET 원격 통신 프레임워크: SRMP, HTTP와 WebSocket을 기반으로 RPC, 스트리밍 푸시, 장치 명령 전달과 자동 업데이트를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 장시간 실행되는 .NET 애플리케이션을 위한 크로스 플랫폼 서비스 프레임워크: 프로그램을 시스템 서비스로 설치하고 시작·중지, 모니터링, 재시작과 자가 복구를 통합적으로 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | NewLife 프로젝트용 dotnet new 템플릿 모음: 관리 백오피스, WebApi, 데이터 계층, 백그라운드 작업, 시스템 데몬과 네트워크 서비스를 아우릅니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **데이터 저장 및 메시징** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 고성능 .NET Redis 클라이언트: 마이크로초 수준의 지연 시간이 특징이며, 연결 풀과 메시지 큐를 내장하고 알리바바 클라우드, 텐센트 클라우드와 화웨이 클라우드 Redis에 맞춰 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 순수 관리형 .NET RocketMQ 클라이언트: Remoting과 gRPC 두 프로토콜을 모두 지원하며 서드파티 의존성이 없고, Apache RocketMQ와 여러 클라우드 메시지 큐에 맞춰 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 서드파티 의존성이 없는 MQTT 프로토콜 구현: 하나의 패키지에서 클라이언트와 브로커를 모두 제공하고 3.1부터 5.0까지 지원하며, 클러스터링, 브리징과 규칙 엔진을 내장했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 순수 C# 하이브리드 데이터베이스: 임베디드와 네트워크 두 모드로 실행되며, 하나의 엔진이 관계형, 시계열, 메시지 큐와 키-값 저장소를 아우릅니다. 폴더만 복사하면 백업과 마이그레이션이 끝납니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 순수 C#으로 구현한 서드파티 의존성 없는 MySQL ADO.NET 드라이버: 파이프라인 방식의 일괄 쓰기와 전 구간 비동기 처리로 처리량을 높이며 XCode와 EF를 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 순수 C# TDengine ADO.NET 드라이버: 주소에 따라 REST, WebSocket 또는 네이티브 RPC를 자동으로 선택하며, 앞의 두 방식은 로컬 동적 라이브러리가 필요 없습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 순수 C#으로 구현한 서드파티 의존성 없는 ADO.NET 드라이버: 하나의 패키지로 PrestoDB와 Trino를 모두 지원하고 XCode 호환을 우선하며, 읽기 전용 EF Core/EF6도 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web 및 분산** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | .NET 백오피스를 빠르게 구축하기 위한 인프라: 엔터티를 정의하면 사용자 권한과 표준 API를 갖춘 관리 백오피스가 완성되며, SSO, OAuth 서버와 멀티테넌트 기능을 내장했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube용 Vue 3 + Element Plus 프런트엔드 스킨: 백엔드에서 컨트롤러와 필드 메타데이터를 정의하면 바로 사용할 수 있는 CRUD 페이지가 완성되며, 부분 재정의와 마이크로 프런트엔드 조립을 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube용 React 19 + Ant Design 6 프런트엔드 스킨: 백엔드 필드 메타데이터에 따라 목록과 폼을 생성하며, NewLife.Cube와 함께 패키지를 추가하기만 하면 완전한 관리 백오피스를 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 분산 애플리케이션의 서비스 등록·검색, 구성, 모니터링, 배포와 게이트웨이를 하나의 플랫폼에 모았습니다. 애플리케이션에는 코드 두 줄만 추가하고 노드에는 에이전트 하나만 설치하면 바로 연동됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 순수 .NET 기반 분산 작업 스케줄링 및 실시간 데이터 컴퓨팅 플랫폼: 큰 작업을 병렬 샤드로 나누고 실패 시 자동으로 재시도하며, 비즈니스 로직은 핸들러 하나만 작성하면 됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, UI 및 비전** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | .NET용 오픈소스 AI 기반 라이브러리: 통합 IChatClient 인터페이스로 47개 모델 서비스 제공업체에 연결하며, 함수 호출, MCP, 멀티모달과 멀티 에이전트 기능을 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | NewLife.AI 기반의 오픈소스 표준 웹 대화 시스템과 AI 게이트웨이: 멀티모델 대화, 스킬과 사용량 관리를 제공하며, 독립적으로 배포하거나 ASP.NET Core에 포함할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 순수 관리형 .NET 이미징 기반 라이브러리: 시스템 그래픽 구성 요소 없이도 여러 형식의 인코딩·디코딩, 픽셀 처리와 2D 렌더링을 수행하며 NativeAOT를 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 산업 제어 HMI, 모니터링 대시보드와 중국 정보기술 자립화 사무 환경을 위한 크로스 플랫폼 UI 프레임워크: 순수 관리형으로 UI 트리, 레이아웃, 스타일과 입력 라우팅을 제공하며, 네이티브 브리지를 우선하고 자체 렌더링을 대안으로 사용합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | .NET용 시각 이해 라이브러리: 픽셀을 검색과 의사 결정에 활용할 수 있는 텍스트, 바코드, 객체와 얼굴 결과로 변환하며, 인식 엔진을 교체할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 테이블과 스트리밍 데이터를 위한 .NET 머신러닝 라이브러리: 데이터 가져오기, 학습, 저장, 예측의 네 단계로 업무 테이블을 배포 가능한 모델로 바꾸며, ONNX를 통해 외부에서 학습한 결과를 재사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **산업 및 IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 사물인터넷 표준 라이브러리: 통합 드라이버 인터페이스, 사물 모델과 전송 계약을 정의하여 IoT 플랫폼과 하드웨어 드라이버를 분리하고, 시리얼 포트, TCP, HTTP 등 범용 드라이버를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 산업 현장용 Modbus 프로토콜 라이브러리: 마스터와 슬레이브를 모두 지원하고 19개 기능 코드와 TCP/UDP/RTU/ASCII 전송을 아우르며, 연속 주소를 묶어 일괄 수집할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 지멘스 S7 프로토콜 라이브러리: 순수 관리형으로 S7-200부터 S7-1500까지의 시리즈에 접속하고 DB와 입출력 영역 읽기·쓰기를 지원하며, PLC 시뮬레이터를 내장하고 IoT 표준 드라이버로도 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 오므론 PLC 프로토콜 라이브러리: FINS/TCP, FINS/UDP와 HostLink로 이더넷 및 시리얼 포트 모델을 지원하며, 서드파티 의존성 없이 메모리 영역 읽기·쓰기와 장치 모니터링을 구현합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 미쓰비시 PLC 통신 라이브러리: 시리얼 FxLinks와 MC, SLMP 이더넷 프레임으로 FX, Q, iQ-R 등 시리즈를 지원하며, 순수 관리형으로 상용 라이선스 라이브러리 없이 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 슈나이더 PLC 통신 드라이버: Modbus TCP를 기반으로 %MW, %M, %I, %QW 같은 네이티브 주소를 해석하며, 태그 기반 읽기·쓰기와 자동 형 변환으로 프로토콜 세부 사항을 숨깁니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA와 OPC DA 프로토콜 드라이버: 두 종류의 OPC 서버를 IoT 포인트 읽기·쓰기 인터페이스로 통일하고 품질 코드와 타임스탬프가 담긴 결과를 반환하여, 공정 제어와 제조업 데이터 수집에 활용됩니다. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP 빌딩 자동화 프로토콜 스택: 순수 관리형으로 장치 검색, 속성 읽기·쓰기, COV 변경 구독과 알람 처리를 구현하며, 클라이언트와 서버를 모두 갖추고 IoT 플랫폼 드라이버로 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN 네트워크 및 애플리케이션 서버 풀스택: 순수 C#으로 구현하여 Semtech 게이트웨이에 연결하고 OTAA/ABP 네트워크 가입, Class A/C 다운링크 스케줄링과 데이터 영속화를 처리합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 경량 IoT 플랫폼과 에지 게이트웨이: 사우스바운드는 NewLife.IoT 드라이버로 장치 데이터를 수집하고, 노스바운드는 HTTP/MQTT로 데이터를 보고하고 제어 명령을 내려보냅니다. 사용자 지정 플랫폼의 스캐폴드로 활용할 수 있습니다. | — |
| **차량 텔레매틱스** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 차량 위치 추적과 모니터링 전 과정: 2011/2013/2019 세 버전 프로토콜과 70개 이상의 메시지 본문을 지원하며, TCP 게이트웨이, 웹 관리와 데이터 소비 서비스를 함께 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 교통부 표준 플랫폼 간 연동 프로토콜: 상위·하위 운송 감독 플랫폼을 위한 클라이언트와 서버를 제공하고 링크 암호화를 지원하며, 2011/2013/2019 세 버전의 업무 메시지를 모두 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 차량용 비디오 프로토콜: RTP를 파싱해 FLV/fMP4로 리먹싱하며, TCP/UDP 접속, HTTP/WebSocket 라이브 스트리밍과 녹화 영상 재생을 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **도메인 컴포넌트** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | .NET용 오픈소스 오피스 문서 라이브러리: 외부 의존성 없이 Excel, Word, PPT, PDF 등 여러 형식을 통합적으로 읽고 쓰며, AI 편집을 위한 구조 스냅샷과 앵커 패치를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | .NET용 크로스 플랫폼 오디오 처리 라이브러리: 순수 관리형 구현을 우선해 인코딩·디코딩, DSP, 음성 전처리와 컨테이너 읽기·쓰기를 제공하며, 신호 체인을 자유롭게 조합할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | IoT 모니터링과 실시간 스트리밍을 위한 .NET 비디오 라이브러리: 프레임 단위 API로 인코딩·디코딩, 컨테이너와 스트림 송출을 구성하며 ONVIF, GB/T 28181 등의 영상 환경을 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 하나의 IMap 인터페이스로 바이두, 고덕, 텐센트, 톈디투 등 지도 서비스를 통합하며, 좌표 상호 변환과 다중 키 서킷 브레이커를 내장해 서비스 공급자를 바꿔도 업무 코드를 수정할 필요가 없습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | 서버용 IPv4 위치 정보 라이브러리: 오프라인에서는 메모리 매핑과 이진 검색으로 전체 테이블을 메모리에 올리지 않으며, 온라인 조회는 선택적으로 사용할 수 있고 캐시를 제공합니다. 데이터 파일은 자동으로 업데이트됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 근태, 근무 편성과 요금 계산을 위한 오프라인 중국 공휴일 라이브러리: 과거 연도의 공휴일과 대체 근무일을 내장하고 미래 연도도 계산할 수 있으며, 음력과 24절기도 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **도구 및 제품** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 개발자와 운영 담당자를 위한 크로스 플랫폼 오프라인 툴박스: 코드 생성, 네트워크 및 산업 장치 디버깅, 암호화·복호화, 정규식과 텍스트 처리 등 자주 쓰는 기능을 통합했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit 테스트 실행 순서 제어 라이브러리: 소스 코드 순서대로 실행할 수 있고 TestOrder 특성으로 우선순위를 지정할 수도 있어, 순서 의존성이 있는 테스트 케이스가 예상대로 실행됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | 프록시 서버 호스트: 하나의 프로세스에서 NAT 포트 포워딩, HTTP 정방향·역방향 프록시를 함께 호스팅하며, 시스템 서비스로 설치할 수 있고 구성 핫 리로드와 NativeAOT를 지원합니다. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 바로 사용할 수 있는 자체 호스팅 Git 플랫폼: 공개·비공개 저장소와 팀·개인 두 수준의 권한을 지원하며, 코드 탐색, Blame 검토와 작업 감사를 내장했습니다. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 구버전 호스트에서 실행할 수 있는 .NET 런타임 설치 프로그램: 운영체제에 맞는 LTS/STS 버전을 자동으로 선택해 사용자 개입 없이 설치하며, 오래된 Windows와 Linux 환경을 지원합니다. | — |

> 배지는 각 프로젝트의 주요 NuGet 패키지를 기준으로 합니다. OPC는 UA와 DA 두 패키지를 나란히 표시하며, 그 밖의 테마 패키지, 확장 패키지와 위성 패키지는 해당 NuGet 페이지에서 확인하세요. 표에 나열되지 않은 다른 구성 요소(Office 확장, 각종 프로토콜 드라이버와 스킨 등)는 [NewLifeX 조직](https://github.com/NewLifeX)과 [newlifex.com](https://newlifex.com)에서 확인하세요.

## 뉴라이프 개발팀

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

뉴라이프 팀(NewLife)은 2002년에 설립되어 20여 년간 .NET, IoT, AI 기술 생태계에 집중하며 100개에 가까운 오픈소스 프로젝트를 주도해 왔습니다(생태계 지도에는 48개 핵심 프로젝트가 수록). "학문에는 선후가 없으며, 이룬 사람이 스승이다"라는 신조를 따릅니다.

오픈소스 프로젝트는 전력, 물류·택배, 의료·건강, 자동차 전자, 산업 제어, 교육, 크로스보더 전자상거래, 기업 관리, 인터넷, 빅데이터와 중국 정보기술 자립화 등 산업 분야에 활용되며, 이들 산업에 소프트웨어와 하드웨어가 결합된 통합 솔루션을 제공합니다.

오픈소스 컴포넌트는 NuGet에서 누적 <!--nuget-total:start-->6.97M<!--nuget-total:end-->회 다운로드되었습니다(생태계 전체 기준, 2026년 12월).

웹사이트: https://newlifex.com · 오픈소스 조직: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>위챗 공식 계정: 智能大石头(스캔하여 팔로우)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## 라이선스
MIT. 저작권 표시를 유지하면 상업용 / 오픈 소스 프로젝트에서 자유롭게 사용할 수 있습니다.

---

