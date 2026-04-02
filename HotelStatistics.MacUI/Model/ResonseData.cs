using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Model
{
    internal class ResonseData
    {
        [JsonPropertyName("data")]
        public string? Data { get; set; }
        [JsonPropertyName("type")]

        public int Type { get; set; }
    }

    public class ResponseData
    {
        public int Code { get; set; }
        public string? Message { get; set; }

        internal static ResponseData Success(string? msg = null)
        {
            return new ResponseData { Code = 0, Message = msg };
        }
    }
    public class ResponseData<T> : ResponseData where T : class
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }

        internal static ResponseData<T> Success(T? t = null)
        {
            return new ResponseData<T> { Code = 0, Message = "获取成功", Data = t };
        }
    }
}
