using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        public string ShopId { get; set; }
        public string ShopName{get; set; }
        public double Price{get; set; }
        public DateTimeOffset Date{get; set; }
        public DateTimeOffset InsertDate{get; set; }
    }
}
