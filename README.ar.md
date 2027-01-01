# NewLife.Map - مكتبة خرائط موحدة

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md)
<!-- lang:end -->

> قد تتأخر هذه الترجمة عن [النسخة الإنجليزية](README.md) التي تُعد المرجع.

NewLife.Map مكتبة مكوّنات خرائط توحّد Baidu وAMap وTencent وTianditu ومنصّة واجهة الخرائط المؤسسية خلف واجهة واحدة. وهي تخفي اختلافات المزوّدين وتوفّر الترميز الجغرافي والترميز العكسي وحساب المسافة وتحويل الإحداثيات وقاطع الدائرة متعدد المفاتيح.

المصدر: https://github.com/NewLifeX/NewLife.Map  
NuGet: `NewLife.Map`  

## بنية المستودع
| المشروع | الدور | الوصف |
| ---- | ---- | ---- |
| `NewLife.Map` | مكتبة مكوّنات الخرائط (حزمة NuGet) | واجهة `IMap` موحّدة + محوّلات متعددة المزوّدين + تحويل الإحداثيات + قاطع دائرة المفاتيح |
| `MapApi` | منصّة واجهة الخرائط المؤسسية (خدمة ويب) | تجميع متعدد المزوّدين + ذاكرة GeoHash متعددة المستويات + لوحة إدارة Cube |
| `XUnitTest` | اختبارات الوحدة | اختبارات الترميز الجغرافي والترميز العكسي والمسافة وتحويل الإحداثيات لكل مزوّد (تُتجاوز حالات التكامل مع الخدمات الحقيقية افتراضيًا) |

## التوثيق
- [المتطلبات](Doc/需求文档.md) — الرؤية والأهداف الأساسية والمتطلبات الوظيفية وقائمة التأجيل
- [قائمة الميزات](Doc/功能清单.md) — رموز الوحدات والميزات مع تتبّع ثلاثي الأبعاد (التنفيذ/الاختبار/التعليقات)
- [البنية المعمارية](Doc/架构设计.md) — الطبقات والمكوّنات والتدفقات الأساسية وقرارات التصميم
- [التحليل التنافسي](Doc/竞品分析.md) — مصفوفة مقارنة وتحليل الفجوات مقابل Geocoding.net / ProjNET / الأغلفة المحلية لمزوّد واحد

## الميزات
- واجهة `IMap` موحّدة تخفي الفروق بين Baidu / AMap / Tencent / Tianditu / الاستضافة الذاتية للمؤسسات (NewLifeMap)؛ تغيير المزوّد لا يتطلّب أي تعديل في الشيفرة
- الترميز الجغرافي (العنوان → الإحداثيات) / الترميز العكسي (الإحداثيات → العنوان)، مع دمج معلومات POI الدلالية تلقائيًا لإكمال مكوّنات العنوان
- مسافة المسار / زمن القيادة، مع تجريد معاملات الاستراتيجية الخاصة بكل مزوّد
- استعلامات التقسيمات الإدارية (AMap / Tencent)، والبحث عن POI / المناطق (Baidu / Tianditu)، وتحديد الموقع عبر IP (Baidu / Tencent / الحل عبر الإنترنت للمنصّة)
- تحويل أنظمة الإحداثيات: صيغ دون اتصال مدمجة لـ WGS84 / GCJ02 / BD09 + تحويل مجمّع عبر الإنترنت لدى المزوّد (مخطط from/to الخاص بـ Baidu مُغلّف)
- تدوير مفاتيح متعددة مع قاطع دائرة تلقائي + استعادة مجدولة؛ تقييد مفتاح واحد أو حظره لا يؤثّر في التوفّر العام
- تحديد معدّل الطلبات عبر token bucket باستخدام `MaxQps` وإحصاءات الطلبات (الإجمالي / معدّل النجاح / متوسط التأخير)، لمنع حظر مفتاح واحد بسبب الطلبات عالية التردّد
- إمكانية إطلاق الاستثناءات عبر `ThrowException`، ما يسهّل المعالجة الموحّدة في الطبقات العليا
- عدة أطر مستهدفة: net45 / net461 / netstandard2.0 / netstandard2.1 (متوافقة مع المشاريع القديمة و.NET الحديثة)
- موقّعة باسم قوي، مناسبة للانعكاس وأنظمة الإضافات
- توطين مدمج في وقت التشغيل: 11 لغة مع الإنجليزية كمصدر واحتياطي؛ وتُترجم رسائل الاستثناءات والسجلات وبيانات تعريف التجميع عبر جداول لغات وقت الترجمة
- تكامل مع سجل Stardust: يكتشف مزوّد `NewLifeMap` عناوين الخوادم تلقائيًا، ما يتيح التبديل السلس بين نسخ متعددة / نشر أزرق-أخضر

## التثبيت
```bash
# الإصدار المستقر
dotnet add package NewLife.Map
# الإصدار التجريبي (قائم على التاريخ)
dotnet add package NewLife.Map --prerelease
```

## البدء السريع
```csharp
using NewLife.Map;
using NewLife.Data;

// اختر مزوّد خرائط محدّدًا (BaiduMap / AMap / WeMap / TianDiTu / NewLifeMap)
var map = new BaiduMap { AppKey = "<BAIDU_AK>" }; // افصل المفاتيح المتعددة بفواصل

// 1. الترميز الجغرافي المباشر: العنوان -> الإحداثيات
var geo = await map.GetGeoAsync("北京市海淀区上地十街10号", city: "北京", coordtype: "bd09ll", formatAddress: true);
Console.WriteLine($"Point: {geo?.Location}  Semantic: {geo?.Title}");

// 2. الترميز الجغرافي العكسي: الإحداثيات -> العنوان
var addr = await map.GetReverseGeoAsync(new GeoPoint(116.30815, 40.056885), "bd09ll");
Console.WriteLine(addr?.Address);

// 3. المسافة (القيادة)
var d = await map.GetDistanceAsync(new GeoPoint(116.30815, 40.056885), new GeoPoint(116.39745, 39.909187), "bd09ll");
Console.WriteLine($"Distance={d?.Distance}m Duration={d?.Duration}s");

// 4. تحويل الإحداثيات (صيغ دون اتصال)
var list = await map.ConvertAsync(new List<GeoPoint> { new(116.30815, 40.056885) }, from: "wgs84", to: "bd09");
Console.WriteLine(list[0]);
```
> يجب استخدام الإحداثيات الكروية (خط الطول/خط العرض)؛ والمخرجات نقطة في نظام الإحداثيات BD09.

## الإنشاء الديناميكي عبر المصنع
```csharp
var m1 = Map.Create("Baidu");           // يطابق لاحقة *Map تلقائيًا
var m2 = Map.Create("AMap");            // AMap
var m3 = Map.Create("NewLifeMap");

// أو أنشئ عبر التعداد
var m4 = MapFactory.Create(MapKinds.TianDiTu);
```
> يُضبط `AppKey` بعد إنشاء المثيل؛ وتُفصل المفاتيح المتعددة بفواصل وتُدوّر داخليًا.

## مزوّدو الخرائط
| المزوّد | الفئة | القدرات الرئيسية | ملاحظات |
| ------ | ---- | -------- | ---- |
| خرائط Baidu | `BaiduMap` | الترميز الجغرافي / العكسي / المسافة / بحث POI / تحديد الموقع عبر IP / تحويل الإحداثيات (عبر الإنترنت + دون اتصال) | `KeyName=ak` |
| AMap | `AMap` | الترميز الجغرافي / العكسي / المسافة / التقسيمات الإدارية | `KeyName=key` |
| خرائط Tencent | `WeMap` | الترميز الجغرافي / العكسي / المسافة / تحديد الموقع عبر IP / التقسيمات الإدارية | `KeyName=key` |
| Tianditu | `TianDiTu` | الترميز الجغرافي / العكسي / المسافة (مع نقاط المرور) / بحث POI | `KeyName=tk` |
| OSM/Nominatim | `NominatimMap` | الترميز الجغرافي / العكسي (مفتوح المصدر، مجاني، بلا مفتاح، WGS84) | لا يتطلّب مفتاحًا |
| منصّة NewLife Map | `NewLifeMap` | واجهة تجميع مؤسسية (تتصل بمنصّة MapApi) | اكتشاف الخدمات عبر Stardust |

> لإضافة مزوّد، راجع «توسيع مزوّد خرائط جديد» أدناه واتبع نمط AMap/BaiduMap.

## تحويل أنظمة الإحداثيات
| الاسم | الوصف | المزوّدون الشائعون |
| ---- | -------- | ---- |
| WGS84 | معيار GPS الدولي | تحديد الموقع الخام للأجهزة |
| GCJ02 | إزاحة تطبّقها الهيئة الوطنية للمساحة والخرائط | AMap / Tencent / معظم الخرائط الصينية عبر الإنترنت |
| BD09 | إزاحة Baidu | Baidu |

```csharp
// تحويل بصيغة دون اتصال، لا يستهلك حصة المزوّد
var p = await map.ConvertAsync(new GeoPoint(lng, lat), from: "wgs84", to: "gcj02");

// تحويل مجمّع عبر الإنترنت من Baidu، قيم from/to مُغلّفة مسبقًا
var list = await map.ConvertAsync(points, from: "wgs84ll", to: "bd09ll");
```

## تدوير مفاتيح AppKey المتعددة وقاطع الدائرة
- مرّر `AppKey="k1,k2,k3"`؛ يزيد كل طلب الفهرس ويأخذ الباقي للتدوير
- عند مطابقة ردّ ما لكلمات مفتاحية غير صالحة (مثل `TOO_FREQUENT` / `LIMIT` / `INVALID`)، يُستدعى `RemoveKey()` لسحب ذلك المفتاح مؤقتًا
- تدخل المفاتيح المسحوبة في `_pendingKeys` ويفحصها مؤقّت `TimerX` ثم تُستعاد تلقائيًا عند حلول موعدها
- سياسة زمن الاستعادة: يوفّرها المستدعي حاليًا (مثل ساعة واحدة)

## منصّة التجميع NewLifeMap
يشير `NewLifeMap` إلى منصّة `MapApi` المدمجة لواجهة الخرائط المؤسسية. تجمع المنصّة عدة مزوّدين وتخزّن النتائج مؤقتًا، فلا يحتاج العملاء إلى معرفة الفروق الأساسية.

```csharp
// الخيار 1: تحديد الخادم مباشرة
var map = new NewLifeMap("http://mapapi.company.local") { AppKey = "<KEY>" };

// الخيار 2: حقن التبعيات + حلّ العناوين تلقائيًا عبر سجل Stardust
services.AddSingleton<IMap, NewLifeMap>();
// يحاول المُنشئ NewLifeMap(IServiceProvider): IRegistry -> StarFactory
```

- يحدّث `ApiHttpClient` المرتبط قائمة عناوين الخوادم تلقائيًا، ما يتيح التبديل السلس أثناء نشر MapApi بنسخ متعددة / نشر أزرق-أخضر
- توفّر المنصّة نقاط النهاية الموحّدة `GET /Map/Geo` و`/Map/ReverseGeo` (الترميز العكسي) و`/Map/GeoAddress` (الترميز المباشر) و`/Map/Distance` (المسافة)؛ وتقلّل ذاكرة GeoHash رباعية المستويات (6–9 أحرف) نداءات المزوّدين

## معالجة الأخطاء
- افتراضيًا: لا يطلق الردّ غير الناجح استثناءً؛ وتعيد الدالة `null`
- مع `map.ThrowException = true;` يُطلق استثناء `Exception` لالتقاطه موحّدًا في الطبقة الخارجية
- معلومات التصحيح لآخر طلب: `LastUrl` / `LastString` / `LastResult` / `LastKey`

## نظرة عامة على الواجهة
```csharp
Task<GeoAddress?> GetGeoAsync(string address, string? city=null, string? coordtype=null, bool formatAddress=false);
Task<GeoAddress?> GetReverseGeoAsync(GeoPoint point, string? coordtype);
Task<Driving?>    GetDistanceAsync(GeoPoint origin, GeoPoint destination, string? coordtype, int type=0);
Task<IList<GeoPoint>> ConvertAsync(IList<GeoPoint> points, string from, string to);
```
الامتدادات (خاصة بالمزوّد):
```csharp
Task<GeoAddress?> PlaceSearchAsync(...);      // بحث POI / المناطق في BaiduMap / Tianditu
Task<IList<GeoArea>> GetAreaAsync(...);       // التقسيمات الإدارية في AMap
Task<IDictionary<string, object?>> IpLocationAsync(...); // تحديد الموقع عبر IP في BaiduMap / WeMap
```

## توسيع مزوّد خرائط جديد
1. أنشئ فئة `XXXMap : Map, IMap`
2. اضبط `Server` / `KeyName`
3. أعد تعريف `InvokeAsync<T>` لتحليل بنية الردّ الموحّدة ورموز الخطأ لدى المزوّد
4. نفّذ `GetGeoAsync` / `GetReverseGeoAsync` / القدرات المطلوبة الأخرى
5. إذا وُجدت إشارات خاصة بالمزوّد لتحديد المعدّل / الإبطال، فأعد تعريف `IsValidKey` لإرجاع true وتشغيل السحب المؤقّت
6. سجّله في المُنشئ الثابت لـ `MapFactory` باستخدام `Register<XXXMap>(MapKinds.XXX)`
7. قدّم اختبارات وحدة تغطّي الوظائف الأساسية والحالات الحدّية

## اختبارات الوحدة
يحتوي المستودع مشروع `XUnitTest`؛ والحلّ هو `NewLife.Map.slnx` (تنسيق XML الجديد في VS 2026 / .NET 10):
- يشغّل افتراضيًا **اختبارات حتمية**: 84 حالة؛ وتغطّي خدمة HTTP محلية وهمية بناء عناوين URL وتحليل الردود لكل مزوّد؛ ويستغرق التنفيذ نحو 0.4–1 ثانية ويعمل بثبات على جميع RID (بما في ذلك CI)
- تُعلَّم اختبارات المزوّدين الحقيقيين / OSM / المنصّة عبر الإنترنت بـ `Category=Integration` و**تُتجاوز افتراضيًا** عبر `IntegrationFact`؛ وسلوك «تشغيل الكل» في مستكشف الاختبارات في VS يطابق `dotnet test`
- لتمكين اختبارات التكامل: اضبط أولًا متغيّر البيئة `NEWLIFE_MAP_INTEGRATION=1` ثم شغّل مع `--filter "Category=Integration"`
- احفظ المفاتيح الحقيقية في أسرار المستخدم المحلية أو متغيّرات البيئة؛ ولا تُثبّتها في المستودع أبدًا

التشغيل (Windows PowerShell):
```powershell
dotnet test -c Release
$env:NEWLIFE_MAP_INTEGRATION = 1
dotnet test -c Release --filter "Category=Integration"   # اختياري: تكامل في بيئة حقيقية
```

## البناء
```bash
dotnet build -c Release
```
توجد المخرجات (بناء متعدد الأطر) في `Bin/`.

## اختبارات التوافق (CI)
تُشغَّل عند push / PR وتغطّي RID الرئيسية:
- مصفوفة اختبارات الوحدة: win-x64 / linux-x64 / linux-arm64 / linux-la64 (LoongArch، محاكاة QEMU + .NET SDK من Loongson، انظر `test.yml`)
- مصفوفة اختبارات الدخان NativeAOT: نفس RID الأربعة (مشروع `AotSmoke`، 19 سيناريو)، انظر `aot.yml`

## خارطة الطريق / TODO
> اكتمل كل شيء في 2026-08-04: تحديد المعدّل المتزامن (MAP-12)، إحصاءات الأعطال (MAP-13)، مقارنة الأداء (MAP-14)

## إدارة الإصدارات
الإصدار الرئيسي = تغييرات التوافق؛ الإصدار الفرعي = ميزات جديدة؛ المراجعة = إصلاحات / تحسينات. ويحمل `VersionSuffix` تاريخًا لتسهيل التعرّف على البناء.

## المساهمة
نرحّب بـ issues / PR: الأخطاء وتحسينات الأداء ودعم مزيد من الخرائط والتوثيق والاختبارات. قبل الإرسال، اقرأ `.github/copilot-instructions.md` للحفاظ على اتساق نمط الشيفرة.

## خريطة المنظومة

تُنظَّم منظومة NewLife في طبقات حسب التبعيات، ولكل مشروع إصداره المستقل ونشره المستقل. الخريطة أدناه متطابقة حرفيًا في جميع مستودعات NewLife؛ ويرتبط كل مشروع بمستودع الشيفرة وبحزمة NuGet المقابلة له.

| المشروع | الوظيفة | التنزيلات |
| --- | --- | --- |
| **الأساس** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | المكتبة الأساسية الجوهرية لمنظومة NewLife: توفّر بشكل موحّد التسجيل والتهيئة والتخزين المؤقت والشبكات والتسلسل والجدولة الزمنية وتتبّع APM، مع الجمع بين الأداء العالي وانخفاض تخصيص الذاكرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | وسيط بيانات .NET عالي الأداء: يوفّر التخزين المؤقت متعدد المستويات والتقسيم التلقائي للجداول وقواعد البيانات والاستعلامات قوية الأنواع، فيدعم جداول مفردة بمستوى عشرات المليارات من الصفوف ويتوافق مع عشرات قواعد البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | مكتبة اتصالات شبكية .NET عالية الأداء: تدعم TCP/UDP وبروتوكول SRMP، وسجّلت على جهاز واحد 1.77 مليون pps و4 ملايين اتصال طويل الأمد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | إطار اتصال عن بُعد موحّد لـ .NET: يحمل RPC والدفع المتدفّق وإرسال أوامر الأجهزة والتحديث التلقائي عبر SRMP وHTTP وWebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | إطار خدمات متعدّد المنصات لتطبيقات .NET طويلة التشغيل: يثبّت البرنامج خدمة نظام، ويوفّر بشكل موحّد التشغيل والإيقاف والمراقبة وإعادة التشغيل والتعافي الذاتي. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | مجموعة قوالب dotnet new لمشاريع NewLife: تغطي لوحة الإدارة وWebApi وطبقة البيانات والمهام الخلفية وحراسة النظام وخدمات الشبكة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **تخزين البيانات والرسائل** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | عميل Redis عالي الأداء لـ .NET: زمن استجابة بمستوى الميكروثانية، مع تجمّع اتصالات وقوائم رسائل مدمجين، ومتوافق مع Redis في Alibaba Cloud وTencent Cloud وHuawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | عميل RocketMQ مُدار بالكامل لـ .NET: يدعم الاتصال عبر Remoting وgRPC معًا، بلا اعتماديات خارجية، ومتوافق مع Apache RocketMQ وخدمات رسائل سحابية من مزوّدين متعددين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | تنفيذ بروتوكول MQTT بلا اعتماديات خارجية: توفّر الحزمة نفسها العميل والوسيط Broker، وتغطي الإصدارات من 3.1 إلى 5.0، مع دعم العناقيد والتجسير ومحرّك قواعد مدمج. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | قاعدة بيانات هجينة بلغة C# خالصة: تعمل بوضعين مدمج وشبكي، ويدمج محرّك واحد العلائقية والسلاسل الزمنية وقوائم الرسائل ومخازن المفتاح-القيمة، ويكفي نسخ المجلد للنسخ الاحتياطي والترحيل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | برنامج تشغيل MySQL ADO.NET بلغة C# خالصة وبلا اعتماديات خارجية: يرفع الإنتاجية عبر الكتابة الدفعية بأسلوب خط الأنابيب والتنفيذ غير المتزامن الشامل، ويدعم XCode وEF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | برنامج تشغيل TDengine ADO.NET بلغة C# خالصة: يختار تلقائيًا وفق العنوان بين REST وWebSocket وRPC الأصلي، ولا يحتاج الأولان إلى مكتبات ديناميكية محلية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | برنامج تشغيل ADO.NET بلغة C# خالصة وبلا اعتماديات خارجية: حزمة واحدة تتوافق مع PrestoDB وTrino، مع أولوية لدعم XCode ودعم EF Core/EF6 للقراءة فقط. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web والأنظمة الموزّعة** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | بنية تحتية سريعة لتطوير لوحات الإدارة على .NET: يكفي تعريف الكيانات لتحصل على لوحة إدارة بصلاحيات المستخدمين وواجهات API قياسية، مع دعم مدمج لـ SSO وخادم OAuth وتعدّد المستأجرين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | سمة واجهة أمامية لـ Cube مبنية على Vue 3 + Element Plus: يكفي تعريف المتحكّمات وبيانات الحقول الوصفية في الخلفية للحصول على صفحات CRUD جاهزة، مع دعم التجاوز الجزئي والتجميع بالواجهات المصغّرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | سمة واجهة أمامية لـ Cube مبنية على React 19 + Ant Design 6: تولّد القوائم والنماذج وفق بيانات الحقول الوصفية من الخلفية، ومع NewLife.Cube يكفي إضافة الحزمة للحصول على لوحة إدارة متكاملة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | تجمع منصة واحدة تسجيل التطبيقات الموزّعة واكتشافها والتهيئة والمراقبة والنشر والبوابة؛ ويكفي التطبيق سطران من الشيفرة وتثبيت وكيل واحد على العقدة للانضمام. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | منصة توزيع المهام والحوسبة الفورية للبيانات بلغة .NET خالصة: تقسّم المهام الكبيرة إلى أجزاء متوازية وتعيد المحاولة تلقائيًا عند الفشل، ويكفي العمل كتابة Handler واحد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **الذكاء الاصطناعي والواجهات والرؤية** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | مكتبة ذكاء اصطناعي مفتوحة المصدر لـ .NET: تربط 47 مزوّد خدمة نماذج عبر واجهة IChatClient الموحّدة، وتوفّر استدعاء الدوال وMCP والقدرات متعدّدة الوسائط والمتعدّدة الوكلاء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | نظام محادثة ويب قياسي مفتوح المصدر وبوابة AI مبنيان على NewLife.AI: يوفّران المحادثة متعدّدة النماذج وإدارة المهارات والاستخدام، ويمكن نشرهما مستقلين أو تضمينهما في ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | مكتبة صور .NET مُدارة بالكامل: تنجز الترميز وفك الترميز للصيغ المتعددة ومعالجة البكسلات والرسم ثنائي الأبعاد دون الحاجة إلى مكوّنات رسوميات النظام، وتدعم NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | إطار واجهات متعدّد المنصات للواجهات البشرية-الآلية HMI في التحكّم الصناعي ولوحات المراقبة ومكاتب الابتكار التقني المحلي: يوفّر بأسلوب مُدار بالكامل شجرة الواجهة والتخطيط والأنماط وتوجيه الإدخال، مع أولوية للجسر الأصلي والرسم الذاتي كبديل احتياطي. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | مكتبة فهم بصري لـ .NET: تحوّل البكسلات إلى نصوص وباركود وأجسام ووجوه قابلة للبحث واتخاذ القرار، مع محرّك تعرّف قابل للاستبدال. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | مكتبة تعلّم آلي لبيانات الجداول والبيانات المتدفّقة لـ .NET: تحوّل جداول العمل إلى نماذج قابلة للنشر عبر أربع خطوات هي جلب البيانات والتدريب والحفظ والتنبؤ، وتعيد استخدام نتائج التدريب الخارجية عبر ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **الصناعة وإنترنت الأشياء** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | مكتبة معايير لإنترنت الأشياء: تعرّف واجهة موحّدة لبرامج التشغيل ونموذج الأجهزة وعقود النقل، وتفصل منصات IoT عن برامج تشغيل العتاد، وتوفّر برامج تشغيل عامة للمنفذ التسلسلي وTCP وHTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | مكتبة بروتوكول Modbus للمواقع الصناعية: تجمع طرفي الرئيس والتابع، وتغطي 19 رمز وظيفة والنقل عبر TCP/UDP/RTU/ASCII، وتدعم الجمع الدفعي بدمج العناوين المتتالية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | مكتبة بروتوكول Siemens S7: تصل بأسلوب مُدار بالكامل إلى سلاسل S7-200 حتى S7-1500 وغيرها، وتدعم قراءة نطاقات DB ومناطق الإدخال/الإخراج وكتابتها، وتضمّ محاكي PLC مدمجًا ويمكن استخدامها برنامج تشغيل قياسيًا لـ IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | مكتبة بروتوكول PLC من Omron: تغطي طرازات الشبكة والمنفذ التسلسلي عبر FINS/TCP وFINS/UDP وHostLink، وتنجز قراءة مناطق التخزين وكتابتها ومراقبة الأجهزة بلا اعتماديات خارجية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | مكتبة اتصال PLC من Mitsubishi: تغطي سلاسل FX وQ وiQ-R وغيرها عبر FxLinks التسلسلي وإطارات MC وSLMP الإيثرنت، وهي مُدارة بالكامل ولا تعتمد على مكتبات ترخيص تجارية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | برنامج تشغيل اتصال PLC من Schneider: يحلّل العناوين الأصلية مثل %MW و%M و%I و%QW عبر Modbus TCP، ويخفي تفاصيل البروتوكول بالقراءة والكتابة على شكل وسوم والتحويل التلقائي للأنواع. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | برنامج تشغيل بروتوكولي OPC UA وOPC DA: يوحّد نوعَي خادم OPC في واجهة قراءة وكتابة لنقاط IoT، ويعيد نتائج مع رمز الجودة والطابع الزمني، موجّهًا للتحكّم في العمليات والجمع في التصنيع. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | مكدّس بروتوكول BACnet/IP لأتمتة المباني: ينفّذ بأسلوب مُدار بالكامل اكتشاف الأجهزة وقراءة الخصائص وكتابتها والاشتراك في تغييرات COV ومعالجة الإنذارات، ويجمع العميل والخادم، ويمكن استخدامه برنامج تشغيل لمنصات IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | مكدّس كامل لخادمَي شبكة LoRaWAN وتطبيقاتها: منفّذ بلغة C# خالصة، يتصل ببوابات Semtech وينجز انضمام OTAA/ABP وجدولة الإرسال الهابط لفئتي Class A/C وحفظ البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | منصة إنترنت أشياء خفيفة وبوابة طرفية: تتصل بالأجهزة في الاتجاه الجنوبي عبر برامج تشغيل NewLife.IoT، وترفع البيانات وتنزّل التحكّم في الاتجاه الشمالي عبر HTTP/MQTT، ويمكن استخدامها هيكلًا لمنصة مخصّصة. | — |
| **تليماتيكا المركبات** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | سلسلة كاملة لتحديد مواقع المركبات ومراقبتها وفق JT/T 808: تغطي إصدارات البروتوكول 2011/2013/2019 وأكثر من 70 جسم رسالة، مع بوابة TCP ولوحة إدارة ويب وخدمات استهلاك البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | بروتوكول JT/T 809 لربط المنصّات وفق المعيار الوزاري: يوفّر العميل والخادم لمنصّات الإشراف على النقل بين المستويات الأعلى والأدنى، ويدعم تشفير الوصلة، ويغطي رسائل الأعمال في الإصدارات 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | بروتوكول JT/T 1078 لفيديو المركبات: يحلّل RTP ويعيد تغليفه بصيغتي FLV/fMP4، ويوفّر الوصول عبر TCP/UDP والبث المباشر عبر HTTP/WebSocket وإعادة تشغيل التسجيلات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **مكوّنات المجال** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | مكتبة مستندات مكتبية مفتوحة المصدر لـ .NET: تقرأ وتكتب Excel وWord وPPT وPDF وغيرها بشكل موحّد بلا اعتماديات خارجية، وتوفّر للتحرير بالذكاء الاصطناعي لقطات للبنية ورقعًا مرتبطة بنقاط إرساء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | مكتبة معالجة صوتية متعدّدة المنصات لـ .NET: تنفّذ الترميز وفك الترميز وDSP والمعالجة المسبقة للكلام وقراءة الحاويات وكتابتها بأسلوب مُدار أولًا، مع إمكانية تركيب سلسلة الإشارات بحرية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | مكتبة فيديو لـ .NET موجّهة لمراقبة إنترنت الأشياء والبث المباشر: تنظّم الترميز وفك الترميز والحاويات ودفع البث عبر API على مستوى الإطار، وتغطي ONVIF وGB/T 28181 وغيرها من سيناريوهات الفيديو. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | توحّد واجهة IMap واحدة خدمات الخرائط مثل Baidu وAMap وTencent وTianditu، مع تحويل الإحداثيات وقاطع الدائرة متعدّد المفاتيح مدمجين، بحيث ينتقل التطبيق بين المزوّدين دون تعديل الشيفرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | مكتبة تحديد موقع عناوين IPv4 موجّهة للخوادم: تعتمد دون اتصال بحثًا ثنائيًا بالتعيين في الذاكرة لتجنّب تحميل الجدول كاملًا، وتوفّر في الوضع المتصل استعلامًا اختياريًا مع تخزين مؤقت، وملف البيانات يُحدَّث تلقائيًا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | مكتبة عطل صينية تعمل دون اتصال للحضور والجداول والفوترة: تضمّ ترتيبات العطل وأيام العمل المعدّلة للسنوات السابقة، ويمكنها استنتاج السنوات المستقبلية، مع التقويم القمري والفصول الشمسية الأربعة والعشرين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **الأدوات والمنتجات** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | صندوق أدوات متعدّد المنصات ويعمل دون اتصال للمطوّرين وفِرق التشغيل: يدمج توليد الشيفرة وتصحيح الشبكات والأجهزة الصناعية والتشفير وفك التشفير والتعبيرات النمطية ومعالجة النصوص وغيرها. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | مكتبة للتحكّم في ترتيب تنفيذ اختبارات xUnit: تدعم التنفيذ بترتيب الشيفرة المصدرية، ويمكنها تحديد الأولوية بسمة TestOrder، لتعمل الحالات المعتمدة على تسلسل معيّن كما هو متوقّع. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | مضيف خادم وكيل: تستضيف العملية الواحدة إعادة توجيه منافذ NAT والوكيل الأمامي والعكسي لـ HTTP، ويمكن تثبيتها خدمة نظام، وتدعم التحديث الفوري للتهيئة وNativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | منصة Git للاستضافة الذاتية جاهزة للاستخدام: تدعم المستودعات العامة والخاصة والصلاحيات على مستويي الفِرق والأفراد، وتضمّ تصفّح الشيفرة ومراجعة Blame وتدقيق العمليات. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | مثبّت بيئة تشغيل .NET يمكن تشغيله من مضيف أقدم: يختار تلقائيًا إصدار LTS/STS وفق النظام ويثبّته بصمت، ويغطي إصدارات Windows القديمة وLinux. | — |

> تعرض الشارات الحزمة الرئيسية لكل مشروع؛ ويعرض OPC حزمتي UA وDA جنبًا إلى جنب، أما بقية حزم السمات وحزم الإضافات والحزم التابعة فمذكورة في صفحاتها على NuGet. للمكوّنات الأخرى غير المدرجة في الجدول (إضافات Office وبرامج تشغيل البروتوكولات والسمات وغيرها) انظر [منظمة NewLifeX](https://github.com/NewLifeX) و[newlifex.com](https://newlifex.com).

## الفريق

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

تأسّس فريق NewLife في عام 2002، وكرّس أكثر من عشرين عامًا لمنظومة تقنيات .NET وإنترنت الأشياء والذكاء الاصطناعي، ويقود ما يقارب 100 مشروع مفتوح المصدر (تضمّ خريطة المنظومة 48 مشروعًا رئيسيًا)، ومبدؤه "لا أسبقية في التعلّم — الإتقان يكسب الاحترام".

تغطي المشاريع مفتوحة المصدر قطاعات الطاقة والخدمات اللوجستية والشحن السريع والرعاية الصحية وإلكترونيات السيارات والتحكّم الصناعي والتعليم والتجارة الإلكترونية العابرة للحدود وإدارة المؤسسات والإنترنت والبيانات الضخمة والابتكار التقني المحلي، وتقدّم لهذه القطاعات حلولًا متكاملة تجمع البرمجيات والعتاد.

نُزّلت المكوّنات مفتوحة المصدر <!--nuget-total:start-->6.97M<!--nuget-total:end--> مرة من NuGet (على مستوى المنظومة بأكملها، حتى 2026-12).

الموقع: https://newlifex.com · المنظمة مفتوحة المصدر: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>حساب WeChat الرسمي: 智能大石头 (امسح للاشتراك)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## الترخيص
MIT؛ احتفظ بإشعار حقوق النشر ويمكنك استخدامها بحرية في المشاريع التجارية / مفتوحة المصدر.

---

