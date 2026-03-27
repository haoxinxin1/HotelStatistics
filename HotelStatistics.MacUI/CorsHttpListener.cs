using Avalonia.Threading;
using HotelStatistics.MacUI.Model;
using HotelStatistics.MacUI.Views;
using Material.Dialog;
using Material.Dialog.Enums;
using Material.Dialog.Icons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI
{
    internal class CorsHttpListener
    {
        private readonly HttpListener _listener;
        private readonly string _url;
        private bool _isRunning;

        public CorsHttpListener(string url)
        {
            _url = url;
            _listener = new HttpListener();
            _listener.Prefixes.Add(url);
        }

        public void Start()
        {
            if (!HttpListener.IsSupported)
            {
                Console.WriteLine("Windows XP SP2 or Server 2003 is required to use the HttpListener class.");
                return;
            }

            _listener.Start();
            _isRunning = true;
            Console.WriteLine($"Listening for requests on {_url}...");

            ThreadPool.QueueUserWorkItem((o) =>
            {
                try
                {
                    while (_isRunning)
                    {
                        var context = _listener.GetContext();
                        ThreadPool.QueueUserWorkItem(ProcessRequest, context);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            });
        }

        public void Stop()
        {
            _isRunning = false;
            _listener.Stop();
            _listener.Close();
            Console.WriteLine("Server stopped.");
        }

        private void ProcessRequest(object state)
        {
            var context = (HttpListenerContext)state;
            var request = context.Request;
            var response = context.Response;

            try
            {
                // 添加 CORS 头部
                AddCorsHeaders(response);

                // 处理预检请求 (OPTIONS)
                if (request.HttpMethod == "OPTIONS")
                {
                    HandlePreflightRequest(response);
                    return;
                }

                // 处理实际请求
                HandleActualRequest(request, response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Request error: {ex.Message}");
                SendErrorResponse(response, HttpStatusCode.InternalServerError, "Internal Server Error");
            }
            finally
            {
                response.Close();
            }
        }

        private void AddCorsHeaders(HttpListenerResponse response)
        {
            // 允许所有来源
            response.Headers.Add("Access-Control-Allow-Origin", "*");

            // 允许所有方法
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");

            // 允许所有头部
            response.Headers.Add("Access-Control-Allow-Headers", "*");

            // 允许暴露自定义头部
            response.Headers.Add("Access-Control-Expose-Headers", "*");

            // 允许携带凭证
            response.Headers.Add("Access-Control-Allow-Credentials", "true");

            // 预检请求缓存时间
            response.Headers.Add("Access-Control-Max-Age", "86400");
        }

        private void HandlePreflightRequest(HttpListenerResponse response)
        {
            // 对于预检请求，只需返回 200 OK
            response.StatusCode = (int)HttpStatusCode.OK;
            response.ContentLength64 = 0;
        }

        private void HandleActualRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            Console.WriteLine($"{DateTime.Now} - {request.HttpMethod} {request.Url.AbsolutePath}");

            // 根据请求方法处理
            switch (request.HttpMethod)
            {
                case "GET":
                    HandleGetRequest(request, response);
                    break;
                case "POST":
                    HandlePostRequest(request, response);
                    break;
                case "PUT":
                    HandlePutRequest(request, response);
                    break;
                case "DELETE":
                    HandleDeleteRequest(request, response);
                    break;
                default:
                    SendErrorResponse(response, HttpStatusCode.MethodNotAllowed, "Method Not Allowed");
                    break;
            }
        }

        private void HandleGetRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            // 示例：返回当前时间
            if (request.Url.AbsolutePath == "/time")
            {
                var responseString = $"{{\"currentTime\": \"{DateTime.Now:O}\"}}";
                SendJsonResponse(response, responseString);
                return;
            }

            // 示例：返回问候语
            if (request.Url.AbsolutePath == "/hello")
            {
                var name = request.QueryString["name"] ?? "World";
                var responseString = $"{{\"message\": \"Hello, {name}!\"}}";
                SendJsonResponse(response, responseString);
                return;
            }

            // 默认响应
            SendJsonResponse(response, $"{{\"message\": \"GET request received\", \"path\": \"{request.Url.AbsolutePath}\"}}");
        }

        private void HandlePostRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            // 读取请求体
            string requestBody;
            using (var reader = new System.IO.StreamReader(request.InputStream, request.ContentEncoding))
            {
                requestBody = reader.ReadToEnd();
            }

            // 解析 JSON 数据
            try
            {

                var data = System.Text.Json.JsonSerializer.Deserialize<ResonseData>(requestBody);
                var responseString = $"{{\"message\": \"POST request received\", \"data\": {System.Text.Json.JsonSerializer.Serialize(data)}}}";

                if (data == null)
                {
                    DialogHelper.CreateAlertDialog(new AlertDialogBuilderParams
                    {
                        SupportingText = "获取登录凭证失败",
                        DialogIcon = DialogIconKind.Error,
                        DialogButtons = DialogHelper.CreateSimpleDialogButtons(DialogButtonsEnum.Ok)
                    }).ShowDialog(MainWindow.SELF);
                    return;
                }
                if (data.Type == 0)
                    App.CookieValue = data.Data;
                else if (data.Type == 1)
                    App.CookieValueXC = data.Data;

                try
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        try
                        {
                            DialogHelper.CreateAlertDialog(new AlertDialogBuilderParams
                            {
                                SupportingText = "已获取登录凭证",
                                DialogIcon = DialogIconKind.Success,
                                DialogButtons = DialogHelper.CreateSimpleDialogButtons(DialogButtonsEnum.Ok)
                            }).ShowDialog(MainWindow.SELF);
                        }
                        catch (Exception e)
                        {

                            throw;
                        };

                    });
                }
                catch (Exception e)
                {

                    throw;
                }

                //MainView.ShowDialog("已获取登录凭证");
                SendJsonResponse(response, responseString);
            }
            catch
            {
                SendJsonResponse(response, $"{{\"message\": \"POST request received\", \"body\": \"{requestBody}\"}}");
                DialogHelper.CreateAlertDialog(new AlertDialogBuilderParams
                {
                    SupportingText = "获取登录凭证失败",
                    DialogIcon = DialogIconKind.Error,
                    DialogButtons = DialogHelper.CreateSimpleDialogButtons(DialogButtonsEnum.Ok)
                }).ShowDialog(MainWindow.SELF);
                return;
            }
        }

        private void HandlePutRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            // 读取请求体
            string requestBody;
            using (var reader = new System.IO.StreamReader(request.InputStream, request.ContentEncoding))
            {
                requestBody = reader.ReadToEnd();
            }

            SendJsonResponse(response, $"{{\"message\": \"PUT request received\", \"body\": \"{requestBody}\"}}");
        }

        private void HandleDeleteRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            SendJsonResponse(response, $"{{\"message\": \"DELETE request received\", \"path\": \"{request.Url.AbsolutePath}\"}}");
        }

        private void SendJsonResponse(HttpListenerResponse response, string json)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
        }

        private void SendErrorResponse(HttpListenerResponse response, HttpStatusCode statusCode, string message)
        {
            response.StatusCode = (int)statusCode;
            var errorResponse = $"{{\"error\": \"{message}\", \"status\": {(int)statusCode}}}";
            byte[] buffer = Encoding.UTF8.GetBytes(errorResponse);
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
        }
    }
}
