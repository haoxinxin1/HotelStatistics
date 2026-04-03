using System.Text;

namespace HotelStatistics.WebApi.Utils
{
    public class InterUtils
    {

        public static async Task<string> GetRespnseData(string url, string requestBody)
        {
            return await GetRespnseData(url, requestBody, null);
        }
        public static async Task<string> GetRespnseData(string url, string requestBody, string cookie)
        {

            var random = new Random();
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));
            httpClient.DefaultRequestHeaders.Add("User-Agent", string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));

            if (string.IsNullOrEmpty(cookie))
            {
                return "";
            }
            httpClient.DefaultRequestHeaders.Add("Cookie", cookie);
            //string requestJson = string.Empty;
            //try
            //{
            //    requestJson = System.Text.Json.JsonSerializer.Serialize(requestBody);
            //}
            //catch (Exception)
            //{

            //}
            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);


            // 读取返回结果
            var responseContent = await response.Content.ReadAsStringAsync();

            return responseContent;
        }
    }
}
