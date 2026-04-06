using HotelStatistics.Tools.Model;
using HotelStatistics.Tools.ResponseData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.Tools
{
    public class CookieMange : IList<CookieData>
    {
        private List<CookieData> cookies=new List<CookieData>();
        public CookieMange(string baseUrl)
        {
            BaseUrl = baseUrl;
        }

        /// <summary>
        /// 酒店服务平台
        /// </summary>
        public static string CTRIPURL { get; } = "https://ctrip.com/";
        /// <summary>
        /// 携程
        /// </summary>
        public static string XieChengURL { get; } = "https://hotels.ctrip.com/";

        public int Count => throw new NotImplementedException();


        public bool IsReadOnly => throw new NotImplementedException();

        /// <summary>
        /// 对应数据库的GroupName
        /// </summary>
        public string BaseUrl { get; }

        public CookieData this[int index] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override string ToString()
        {
            if (cookies == null || !cookies.Any()) return string.Empty;
            var cookieStr = string.Join(";", cookies.Select(i => $"{i.Name}={i.Value}"));
            return cookieStr;
        }

        /// <summary>是否过期</summary>
        public async Task<bool> IsExpired()
        {
            if (cookies == null || !cookies.Any()) return false;
            var group = cookies.FirstOrDefault()?.GroupName;
            if (string.IsNullOrEmpty(group)) return false;
            var cookieStr = this.ToString();
            if (group == CTRIPURL)
            {
                var url = "https://ebooking.ctrip.com/restapi/soa2/24278/getEbkResourceBanner";
                var response = await HttpHelper.Post<EbookLoginInterfaceStatusRepData>(url, string.Empty, cookieStr);
                if (response == null || response.ResStatus == null) return false;
                return response.ResStatus.Rccode == 200;
            }
            else if (group == XieChengURL)
            {
                var url = "https://messagelist.ctrip.com/message/message/messagelist/getMsgListWithPagination?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1775441995700-6664710";
                var response = await HttpHelper.Post<string>(url, string.Empty, cookieStr);
                if (string.IsNullOrEmpty(response)) return false;
                return !response.StartsWith("<html");
            }
            return false;
        }

        public int IndexOf(CookieData item)
        {
            throw new NotImplementedException();
        }

        public void Insert(int index, CookieData item)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public void Add(CookieData item)
        {
            cookies.Add(item);
        }

        public void Clear()
        {
            this.cookies.Clear();
        }

        public bool Contains(CookieData item)
        {
            throw new NotImplementedException();
        }

        public void CopyTo(CookieData[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        public bool Remove(CookieData item)
        {
            throw new NotImplementedException();
        }

        public IEnumerator<CookieData> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }


        public void UpdateCookie()
        {
            var cookieDatas = DBTools.GetCookies(BaseUrl).ToBlockingEnumerable();
            this.cookies.Clear();
            foreach (var item in cookieDatas.ToArray())
            {
                this.cookies.Add(item);
            }
        }
    }
}
