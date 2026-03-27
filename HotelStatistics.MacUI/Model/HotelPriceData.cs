using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Model
{
    internal class HotelPriceData
    {
        [JsonPropertyName("data")]
        public PriceCalendarInfo? Data { get; set; }

        [JsonPropertyName("htlSpiderActionErrorCode")]
        public int? HtlSpiderActionErrorCode { get; set; }


        [JsonPropertyName("ResponseStatus")]
        public object? ResponseStatus { get; set; }

        public class PriceCalendarInfo
        {
            [JsonPropertyName("priceCalendarInfos")]
            public HotelPriceDataInfo[]? PriceCalendarInfos { get; set; }
        }
        public class HotelPriceDataInfo
        {
            //ValueKind = Object : "{"date":"2026-03-27","minPrice":"855","showPriceType":"2"}"
            [JsonPropertyName("date")]
            public DateTime Date { get; set; }
            [JsonPropertyName("minPrice")]
            public string? MinPrice { get; set; }
            [JsonPropertyName("showPriceType")]
            public string? ShowPriceType { get; set; }

            [JsonIgnore]
            public double? MinPriceValue
            {
                get 
                {
                    if (!double.TryParse(MinPrice?.Trim().Replace(",",""), out double value)) return null;
                    return value; 
                
                }
            }

        }
    }

}
