using Xunit;

namespace XUnitTest;

/// <summary>独立集合定义</summary>
/// <remarks>
/// 所有不改写全局语言的用例归入本集合：集合之间并行执行，但本集合与 "GlobalState" 串行，
/// 避免多语言用例改写 Localization.Culture 时与其它用例互相干扰。
/// </remarks>
[CollectionDefinition("Isolated")]
public class IsolatedCollectionDefinition { }
