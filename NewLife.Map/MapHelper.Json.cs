using NewLife.Data;
using NewLife.Map.Models;

namespace NewLife.Map;

/// <summary>助手类。厂商响应字典到地址模型的显式赋值</summary>
/// <remarks>
/// 厂商响应字段名各不相同，显式映射替代 JsonReader 按属性名反射赋值。
/// 裁剪/NativeAOT 环境无法保证反射赋值所依赖的成员保留，显式赋值路径完全静态可分析。
/// </remarks>
public static partial class MapHelper
{
    /// <summary>填充百度逆地理编码 addressComponent，字段名 short 版本与 GeoAddress 不同</summary>
    /// <param name="geo">地理地址</param>
    /// <param name="component">addressComponent 字典</param>
    internal static void FillBaiduAddress(GeoAddress geo, IDictionary<String, Object> component)
    {
        geo.Province = component["province"] + "";
        geo.City = component["city"] + "";
        geo.District = component["district"] + "";
        geo.Street = component["street"] + "";
        geo.Township = component["town"] + "";
        geo.Towncode = component["town_code"].ToInt();
        geo.Code = component["adcode"].ToInt();
        geo.StreetNumber = component["street_number"] + "";
    }

    /// <summary>填充腾讯逆地理编码 address_component</summary>
    /// <param name="geo">地理地址</param>
    /// <param name="component">address_component 字典</param>
    internal static void FillWeMapAddress(GeoAddress geo, IDictionary<String, Object> component)
    {
        geo.Country = component["nation"] + "";
        geo.Province = component["province"] + "";
        geo.City = component["city"] + "";
        geo.District = component["district"] + "";
        geo.Street = component["street"] + "";
        geo.StreetNumber = component["street_number"] + "";
    }

    /// <summary>填充天地图逆地理编码 addressComponent，字段名与 GeoAddress 不同</summary>
    /// <param name="geo">地理地址</param>
    /// <param name="component">addressComponent 字典</param>
    internal static void FillTianDiTuAddress(GeoAddress geo, IDictionary<String, Object> component)
    {
        geo.Country = component["nation"] + "";
        geo.Province = component["province"] + "";
        geo.City = component["city"] + "";
        geo.District = component["county"] + "";

        geo.Code = (component["county_code"] + "").TrimPrefix("156").ToInt();

        geo.Name = component["poi"] + "";
        geo.Title = component["address"] + "";

        geo.Street = component["road"] + "";
        geo.StreetNumber = component["street_number"] + "";
    }

    /// <summary>填充高德行政区划 districts 节点</summary>
    /// <param name="area">地理区域</param>
    /// <param name="district">districts 节点字典</param>
    internal static void FillGeoArea(GeoArea area, IDictionary<String, Object> district)
    {
        // level 在行政区划响应中可能是字符串或列表，列表中取第一个
        if (district["level"] is IList<Object> levels && levels.Count > 0)
            area.Level = levels[0] + "";
        else
            area.Level = district["level"] + "";

        area.Name = district["name"] + "";
        area.Center = district["center"] + "";
        area.Polyline = district["polyline"] + "";
    }

    /// <summary>把解析得到的字典按静态类型转换。仅支持字典本身与字典列表</summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="rs">解析得到的字典或字典列表</param>
    /// <returns></returns>
    /// <remarks>按属性名反射复制无法保证裁剪后目标成员仍被保留，显式转换路径静态可分析，AOT 下行为确定</remarks>
    internal static T? ConvertDictionary<T>(Object rs) where T : class
    {
        if (rs is T value) return value;
        if (rs is IList<Object> list && typeof(T).IsAssignableFrom(typeof(List<Object>))) return list as T;

        throw new NotSupportedException(L.T("Dictionary-to-object conversion is only supported for dictionary types."));
    }
}
