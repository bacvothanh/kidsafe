using System.Globalization;
using System.Windows.Data;

namespace KidSafe.WPF;

/// <summary>
/// Converts minutes to hours (rounded)
/// </summary>
public class MinutesToHoursConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int minutes)
        {
            return Math.Round(minutes / 60.0, 1);
        }
        return 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
