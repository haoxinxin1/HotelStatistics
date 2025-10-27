using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Model
{
    internal class CommentTemplatesData
    {

        [JsonPropertyName("commentCount")]
        public int CommentCount  { get; set; }
        [JsonPropertyName("currentPageIndex")]
        public int CurrentPageIndex  { get; set; }
        [JsonPropertyName("pageCount")]
        public int PageCount   { get; set; }

        [JsonPropertyName("commentlist")]
        public CommentlistItem[] Commentlist { get; set; }
    }

    public class CommentlistItem
    {
        [JsonPropertyName("avgScore")]
        public double AvgScore { get; set; }
    }
}
