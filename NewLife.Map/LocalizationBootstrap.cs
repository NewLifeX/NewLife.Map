using System.Runtime.CompilerServices;

namespace NewLife.Map;

/// <summary>本地化词表注册入口</summary>
/// <remarks>NewLife.Core 12.2 对旧目标框架生成静态构造的 LocalizationTable，缺少运行时可识别的 ModuleInitializerAttribute；
/// 这里在模块加载时触发该类型静态构造，恢复组件加载即注册词表的原有语义</remarks>
internal static class LocalizationBootstrap
{
    /// <summary>在模块加载时触发词表注册</summary>
    [ModuleInitializer]
    internal static void RegisterTables() => RuntimeHelpers.RunClassConstructor(typeof(NewLife.LocalizationTable).TypeHandle);
}
