using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ZongziTEK.BlackboardSticker.Converters
{
    [ValueConversion(typeof(string), typeof(Visibility))]
    public class TextEmptyToCollapsedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = value as string;
            return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
