using System.Globalization;
using System.Windows.Data;

namespace MesonApp.Converters
{
    public class NullToBoolConverter : IValueConverter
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
            bool ret = invert ? isNull : !isNull;
            return ret;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
