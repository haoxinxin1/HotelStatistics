using HotelStatistics.Tools;
using System.Net;

namespace HotelStatistics.WebApi
{
    public static class ApplicationData
    {
        public static Tools.CookieMange CookieCtrip { get;  } = new CookieMange(CookieMange.CTRIPURL);
        public static Tools.CookieMange CookieXieCheng { get; }=new CookieMange(CookieMange.XieChengURL);



    }
}
