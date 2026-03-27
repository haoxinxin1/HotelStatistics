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
}
