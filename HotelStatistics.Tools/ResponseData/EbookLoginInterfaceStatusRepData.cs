using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.Tools.ResponseData
{
    public class EbookLoginInterfaceStatusRepData
    {
        [JsonPropertyName("resStatus")]
        public ResStatusRepData? ResStatus { get; set; }
    }
    public class ResStatusRepData
    {
        [JsonPropertyName("rcode")]
        public int Rccode { get; set; }
    }
}
