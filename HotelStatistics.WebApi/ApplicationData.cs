using HotelStatistics.Tools;
using System.Net;

namespace HotelStatistics.WebApi
{
    public static class ApplicationData
    {
        public static CookieMange CookieCtrip { get;  } = new CookieMange(CookieMange.CTRIPURL);
        public static CookieMange CookieXieCheng { get; }=new CookieMange(CookieMange.XieChengURL);



    }
}
