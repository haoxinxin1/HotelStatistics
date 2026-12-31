using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using HotelStatistics.MacUI;
using HotelStatistics.Tools;
using HotelStatistics.Tools.Model;
using HotelStatistics.Tools.ResponseData;

namespace HotelStatistics.MacUI.Desktop;

/// <summary>
/// 本地凭证接收服务：浏览器扩展把登录凭证推送过来，桌面端直接入库使用
/// </summary>
public static class LocalServer
{
    public const string BaseUrl = "http://localhost:5093/";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static HttpListener? _listener;

    public static void Start()
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add(BaseUrl);
        _listener.Start();
        _ = Task.Run(ListenLoopAsync);
    }

    private static async Task ListenLoopAsync()
    {
        while (_listener?.IsListening == true)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception)
            {
                return;
            }
            _ = Task.Run(() => HandleAsync(context));
        }
    }

    private static async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        SetCorsHeaders(response);

        ResponseData result;
        try
        {
            if (request.HttpMethod == "OPTIONS")
            {
                response.StatusCode = (int)HttpStatusCode.NoContent;
                response.Close();
                return;
            }

            var path = request.Url?.AbsolutePath.Trim('/').ToLowerInvariant();
            var groupName = path switch
            {
                "cookie/ctrip" => CookieMange.CTRIPURL,
                "cookie/xiecheng" => CookieMange.XieChengURL,
                _ => null
            };
            if (groupName == null)
            {
                WriteJson(response, ResponseData.Failed("未知接口"));
                return;
            }

            if (request.HttpMethod == "POST")
            {
                using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
                var body = await reader.ReadToEndAsync();
                var cookies = JsonSerializer.Deserialize<CookieData[]>(body, JsonOptions) ?? Array.Empty<CookieData>();
                await CookieStore.SaveAsync(cookies, groupName);

                result = await CookieStore.IsExpiredAsync(groupName) ? ResponseData.Success() : ResponseData.Failed();
            }
            else if (request.HttpMethod == "DELETE")
            {
                //清空已保存的凭证
                await CookieStore.ClearAsync();
                result = ResponseData.Success();
            }
            else
            {
                var cookie = CookieStore.Get(groupName).ToString();
                result = !string.IsNullOrEmpty(cookie) && await CookieStore.IsExpiredAsync(groupName)
                    ? ResponseData<string>.Success(cookie)
                    : ResponseData.Failed();
            }
        }
        catch (Exception e)
        {
            result = ResponseData.Failed(e.Message);
        }

        WriteJson(response, result);
    }

    private static void WriteJson(HttpListenerResponse response, ResponseData data)
    {
        var buffer = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data, data.GetType()));
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.Close();
    }

    private static void SetCorsHeaders(HttpListenerResponse response)
    {
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, DELETE, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
        response.Headers.Add("Access-Control-Allow-Private-Network", "true");
    }
}
