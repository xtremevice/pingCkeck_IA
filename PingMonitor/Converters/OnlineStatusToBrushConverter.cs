using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace PingMonitor.Converters;

public class OnlineStatusToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isOnline)
        {
            return isOnline ? Brushes.SeaGreen : Brushes.IndianRed;
        }
        return Brushes.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
