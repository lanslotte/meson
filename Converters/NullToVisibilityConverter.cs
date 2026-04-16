using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MesonApp.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isNull = value == null;
            bool invert = false;
            var paramStr = parameter as string;
            if (!string.IsNullOrEmpty(paramStr) && paramStr.Equals("invert", StringComparison.OrdinalIgnoreCase))
            {
                invert = true;
            }
            bool visible = invert ? isNull : !isNull;
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}