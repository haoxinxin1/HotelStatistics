using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.Tools.ResponseData
{
    public class ResponseData
    {

        [JsonPropertyName("code")]
        public int Code { get; set; }
        [JsonPropertyName("message")]
        public string? Message { get; set; }

        public static ResponseData Failed(string? errMsg = null)
        {
            return new ResponseData { Code = 1, Message = errMsg };
        }

        public static ResponseData Success()
        {
            return new ResponseData { Code = 0, Message = string.Empty };
        }
    }
    public class ResponseData<T> : ResponseData where T : class
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }

        public static ResponseData<T> Success(T? t = null)
        {
            return new ResponseData<T> { Code = 0, Message = "获取成功", Data = t };
        }

    }
}
