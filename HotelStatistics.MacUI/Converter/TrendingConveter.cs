using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Converter
{
    internal class TrendingConveter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null||!double.TryParse(value.ToString(),out var num)) return false;
            if(parameter == null) return false;
            if (parameter.ToString() == "+")
            {
                return num > 0;
            }
            else if (parameter.ToString() == "-")
            {
                return num < 0;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
