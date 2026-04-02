using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.DBModel
{


    public class ShopPriceData:DBBaseModel
    {
        public ShopPriceData()
        {
            ShopName=string.Empty;
            ShopId = string.Empty;
        }

        [JsonPropertyName("shopId")]
        public string ShopId { get; set; }
        [JsonPropertyName("shopName")]
        public string ShopName{get; set; }
        [JsonPropertyName("price")]
        public double Price{get; set; }
        [JsonPropertyName("date")]
        public DateTimeOffset Date{get; set; }
        [JsonPropertyName("insertDate")]
        public DateTimeOffset InsertDate{get; set; }
    }
}
