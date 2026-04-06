using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.Tools
{
    public static class GlobalData
    {
#if DEBUG
        public static string BaseServerUrl = "http://127.0.0.1:5093/";
#else

    public static string BaseServerUrl = "http://101.43.42.23:5000/";
#endif
        public static (string name, string id)[] HotelIds = new (string, string)[]
        {
            ("北京王府井绿发智选假日酒店","112903238"),
            ("北京东直门智选假日酒店","436921"),
            ("北京昆泰嘉华酒店","429533"),
            ("北京朝阳门雅宝路亚朵酒店","48611068"),
            ("北京天安门王府井步行街亚朵酒店","80949097"),
            ("北京王府井天伦王朝酒店","419461"),
            ("北京天伦松鹤大饭店","443694"),
            ("北京丽亭酒店（王府井店）","425031"),
        };
    }
}
