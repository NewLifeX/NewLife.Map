# NewLife.Map 版本更新记录

## v2.9.2027.0101 (2027-01-01)

### 地图提供者
- **逆地理字段补齐**：高德、百度、腾讯、天地图逆地理与地点检索改用显式字段映射，补齐省市区、街道、门牌与地址组件；天地图保留完整地址，不再被 `addressComponent.address` 覆盖
- **行政区划兼容**：高德行政区划兼容 `level` 为字符串或数组两种返回，补齐 `center`/`polyline` 映射；腾讯地理编码补齐 `title` 到名称的映射
- **扩展点**：`Map` 新增受保护 `Convert<T>`，派生类可重写字典转换；内置提供者重写为只做类型转换

### NativeAOT 与裁剪
- **显式映射替代反射**：厂商响应不再用 `JsonReader.ToObject` 按属性名反射赋值，改由 `MapHelper` 静态映射，裁剪/NativeAOT 下字段不再静默丢失
- **统一创建路径**：`Map.Create` 的工厂注册与反射扫描两条路径统一走 `CreateInstance(Type)`，构造函数缺失统一返回 null；NativeAOT 下扫描兜底自然为空
- **AOT 分析器**：AotSmoke 开启 `IsAotCompatible`，新增提供者显式取值与字典转换场景（18 → 19 个），IL 告警收敛为唯一 1 条白名单

### 平台适配
- **MapApi**：随 XCode 12.4 迁移 `Meta.Interceptors` → `Meta.Filters`、`Area.FindByIDs` → `FindByIds`，改用 Stardust 3 参数 `AddStardust` 消除重载二义
- **Core 12.2 本地化**：移除旧 `ModuleInitializerAttribute` 垫片，新增模块初始化入口触发源生成器词表注册，保持 11 种语言在全部目标框架加载即生效

### 依赖更新
- 主包升级 NewLife.Core 至 12.2.2027.101、NewLife.Stardust 至 3.12.2027.101 正式版
- 测试与示例同步升级 NewLife.Stardust.Extensions 3.12.2027.101、NewLife.XCode 12.5.2027.101、NewLife.UnitTest 1.2.2026.1201；MapApi 另升级 NewLife.IP 至 2.7.2027.101，NewLife.Cube.Core 保持 6.17.2026.1202

### 测试与质量
- **测试隔离**：确定性用例归入 `Isolated` 集合与全局语言用例串行，补充高德行政区划 `level`/`center` 断言与天地图完整地址断言；确定性测试 98 个通过，真实服务集成测试 17 个默认跳过
- **文档**：功能清单、架构设计与需求文档同步 AOT 裁剪与依赖升级说明

---

## v2.8.2026.1024 (2026-10-24)

### 运行时多语言
- **11 种语言词表**：新增 `Locales/*.yml`，覆盖异常、日志、接口消息、程序集标题/描述与提供者显示名；英文为源文与回退
- **带前缀日志**：`Map.WriteLog/WriteError` 改用 NewLife.Core 的 `InfoPrefixed/ErrorPrefixed`，默认 `[提供者]` 前缀，前缀不参与翻译
- **请求语言切换**：MapApi 按 `Accept-Language` 的 q 权重切换请求语言，支持 `Localization:Culture` / `Localization:LogCulture` 固定界面与日志语言
- **包内 README**：NuGet 包内置 `README.nuget.md`，支持多语言入口

### 地图提供者
- **天地图 POI 检索**：改用官方二代 v2/search，支持行政区划区域搜索与普通搜索，修正原接口与响应解析
- **失效密钥识别**：仅按失效关键词判定，`INVALID_USER_KEY` 等真实失效消息恢复触发熔断
- **Nominatim 解析**：`Map.InvokeAsync` 改用实例 JsonParser，兼容 JSON 数组根，修复 search 恒返回 null
- **镜像部署**：AMap/WeMap 地理编码接口改为相对 Server，支持镜像部署与测试注入

### 平台与工具
- **MapApi 本地化**：运行时消息、配置元数据与接口错误本地化，支持按请求语言输出
- **NativeAOT**：新增 `AotSmoke` 18 个场景，win-x64 / linux-x64 / linux-arm64 原生运行 + linux-loongarch64 JIT 仿真；`Map.Create` 优先匹配工厂注册表，反射扫描仅作兜底
- **移动端冒烟**：新增 Android/iOS 冒烟工程与 CI

### 测试与质量
- **测试分层**：确定性桩测试（默认运行）与真实服务集成测试（`Category=Integration`，默认跳过）分离；确定性用例 98 个
- **多 RID CI**：win-x64 / linux-x64 / linux-arm64 阻断 + linux-la64 观察期非阻塞
- **依赖升级**：NewLife.Core 12.0.2026.1024、Stardust 3.10、XCode 12.2、Cube 6.15

### 发布与工程化
- **发布渠道**：正式版同时推送 GitHub Packages 与 NuGet.org，tag 触发时创建 GitHub Release 并附加 nupkg/snupkg；beta 包同步推送两个源
- **解决方案**：迁移为 `NewLife.Map.slnx`；校验脚本迁入 `tools/`
- **文档**：11 种语言 README，需求/功能清单/架构/竞品文档同步

---

## v2.7.2026.0804 (2026-08-04)

### 地图提供者
- **OSM/Nominatim 开源数据源**：新增无 Key 免费海外地图提供者 `NominatimMap`，支持地理编码与逆地理编码（WGS84），无需申请 Key 即可使用
- **腾讯行政区划**：WeMap 新增 `GetAreaAsync` 行政区划查询，支持省/市/区三级列表与子级区划获取

### 平台能力（MapApi）
- **正向地理编码与驾驶距离**：NewLifeMap 与 MapApi 平台补齐 `GeoAddress` / `Distance` 统一端点，平台侧聚合多厂商实现
- **在线 IP 解析**：MapApi 新增 IP 解析端点，基于 NewLife.IP 离线库，支持物理地址查询

### 性能与可靠性
- **令牌桶限速**：Map 基类新增 `MaxQps` 每秒请求上限，固定间隔限速，避免单 Key 高频请求被厂商封禁
- **故障统计**：Map 基类内置请求总数 / 成功 / 失败 / 成功率 / 平均耗时统计及按 Key 计数，便于监控告警
- **坐标转换基准测试**：新增 `NewLife.Map.Benchmark` 项目，提供坐标转换性能基准测试

### 重构与优化
- **模型重构**：`GeoAddress` / `GeoPoint` 移至 `NewLife.Map.Models` 命名空间，结构更清晰
- **坐标转换健壮性**：修复坐标转换边界场景问题，`GeoPoint` 空值兼容性提升，地图解析优化
- **依赖升级**：升级核心及第三方依赖包至 2026.7 最新版

### 测试与质量
- **测试补充**：新增基类 / 工厂 / 多 Key 熔断 / 模型 / Nominatim / 限速等测试类，累计 41 测试 28 通过
- **文档体系**：重构需求文档 / 功能清单 / 架构设计 / 竞品分析文档体系

### Bug 修复
- **[fix]** 修复 MapApi SQLite 驱动问题
- **[fix]** 修复坐标转换在边界输入下的异常

---

## v2.6.2026.0102 (2026-01-02)

（上一版本，历史记录）
