using Avalonia.Data.Converters;
using HotelStatistics.MacUI.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Converter
{
    internal class MuitipleSeachDateCheckConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value == null|| parameter==null) return false;

            if (!Enum.TryParse<MultipleSeachDateType>(value.ToString(), out var @enum1)) return false;
            if (!Enum.TryParse<MultipleSeachDateType>(parameter.ToString(), out var @enum2)) return false;

            return @enum1 == @enum2;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {

            if(value== null || parameter == null) return null;

            if(value  is not bool b) return null;
            if (!Enum.TryParse<MultipleSeachDateType>(parameter.ToString(), out var m)) return null;

            if(b) return m;
            return null;
        }
    }
}
