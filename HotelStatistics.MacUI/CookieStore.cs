using HotelStatistics.Tools;
using HotelStatistics.Tools.Model;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI;

/// <summary>
/// 本地登录凭证：浏览器扩展推送到桌面端后保存到本地数据库，桌面端各功能直接读取
/// </summary>
public static class CookieStore
{
    public static CookieMange CookieCtrip { get; } = new CookieMange(CookieMange.CTRIPURL);
    public static CookieMange CookieXieCheng { get; } = new CookieMange(CookieMange.XieChengURL);

    /// <summary>
    /// 从数据库加载最近一次保存的凭证
    /// </summary>
    public static void Initialize()
    {
        CookieCtrip.UpdateCookie();
        CookieXieCheng.UpdateCookie();
    }

    public static CookieMange Get(string groupName)
        => groupName == CookieMange.CTRIPURL ? CookieCtrip : CookieXieCheng;

    /// <summary>
    /// 保存浏览器扩展推送的凭证
    /// </summary>
    public static async Task SaveAsync(CookieData[] cookies, string groupName)
    {
        foreach (var item in cookies)
        {
            item.GroupName = groupName;
        }
        await DBTools.AddCookies(cookies);

        var cookieMange = Get(groupName);
        cookieMange.Clear();
        foreach (var item in cookies)
        {
            cookieMange.Add(item);
        }
    }

    /// <summary>
    /// 凭证是否已过期（false 表示凭证有效）
    /// </summary>
    public static Task<bool> IsExpiredAsync(string groupName) => Get(groupName).IsExpired();

    /// <summary>
    /// 清空已保存的凭证（清空 CookieData 表）
    /// </summary>
    public static async Task ClearAsync()
    {
        await DBTools.ClearCookies();
        CookieCtrip.Clear();
        CookieXieCheng.Clear();
    }
}
