using System;
using System.Net;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;

namespace HotelStatistics.Tools
{
    public class HttpHelper
    {
        public static async Task<T?> Get<T>(string baseurl) where T : class
        {
            return await Get<T>(baseurl, string.Empty);
        }
        public static async Task<T?> Get<T>(string baseurl,  params (string key, string value)[] paramter) where T : class
        {
            return await Get<T>(baseurl, string.Empty, paramter);
        }
        public static async Task<T?> Get<T>(string baseurl,string cookie,params (string key,string value)[] paramter) where T:class
        {
            using var httpClient = new HttpClient();
            var query = System.Web.HttpUtility.ParseQueryString(string.Empty);
            foreach (var param in paramter)
            {
                query[param.key] = param.value;
            }
            string responseData=string.Empty;
            try
            {
                var responseMsg = await httpClient.GetAsync($"{baseurl}?{query}");
                responseData = await responseMsg.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                LogTools.LogErrorAction(LogTools.Format(
                    $"响应数据获取错误:{e.Message}",
                    $"地址:{baseurl}?{query}",
                    $"cookie:{cookie}",
                    $"response:{responseData}"));
                return default(T);
            }

            if (typeof(string) == typeof(T)) return responseData as T;
            try
            {
                var result = System.Text.Json.JsonSerializer.Deserialize<T>(responseData);
                return result;
            }
            catch (Exception e)
            {
                LogTools.LogErrorAction(LogTools.Format(
                    $"响应数据转换错误:{e.Message}",
                    $"地址:{baseurl}?{query}",
                    $"cookie:{cookie}",
                    $"response:{responseData}"));
                return default(T);
            }
        }
        public static async Task<TOut?> Post<TIn, TOut>(string url, TIn requestBody, string cookie) where TOut : class
        {
            StringContent ? content = null;
            try
            {
                var requestJson = System.Text.Json.JsonSerializer.Serialize(requestBody);
                content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            }
            catch (Exception e)
            {
                LogTools.LogErrorAction(LogTools.Format(
                    $"请求数据转换错误:{e.Message}",
                    $"地址:{url}",
                    $"cookie:{cookie}",
                    $"requestBody:{requestBody}"
                    ));
            }
            return  await Post<TOut>(url, content?.ReadAsStringAsync().Result ?? string.Empty, cookie);
        }
        public static async Task<TOut?> Post<TOut>(string url, string requestBody, string cookie) where TOut : class
        {

            var random = new Random();
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));
            httpClient.DefaultRequestHeaders.Add("User-Agent", string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));

            if (string.IsNullOrEmpty(cookie))
            {
                return null;
            }
            httpClient.DefaultRequestHeaders.Add("Cookie", cookie);
            StringContent? content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);
            // 读取返回结果
            string responseContent=string.Empty;
            try
            {
                responseContent = await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {

                LogTools.LogErrorAction(LogTools.Format(
                    $"请求数据获取错误:{e.Message}",
                    $"地址:{url}",
                    $"cookie:{cookie}",
                    $"requestBody:{requestBody}"
                    ));
            }
            if (string.IsNullOrEmpty(responseContent)) return null;
            if (typeof(string) == typeof(TOut)) return responseContent as TOut;



            try
            {
                var res = System.Text.Json.JsonSerializer.Deserialize<TOut>(responseContent);
                return res;
            }
            catch (Exception e)
            {
                LogTools.LogErrorAction(LogTools.Format(
                    $"响应数据转换错误:{e.Message}", 
                    $"地址:{url}", 
                    $"cookie:{cookie}",
                    $"requestBody:{requestBody}",
                    $"response:{responseContent}"));
                return null;
            }
        }
    }
}
