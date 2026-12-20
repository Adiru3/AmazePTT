using System;
using System.Globalization;
using System.Windows.Data;

namespace AmazePTT
{
    public class AudioLevelToWidthConverter : IValueConverter, IMultiValueConverter
    {
        public static AudioLevelToWidthConverter Instance { get; } = new AudioLevelToWidthConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is float level)
            {
                double maxWidth = 340.0;
                if (parameter is string s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
                {
                    maxWidth = parsed;
                }
                double clampedLevel = Math.Clamp((double)level, 0.0, 1.0);
                return clampedLevel * maxWidth;
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 &&
                values[0] is float level &&
                values[1] is double containerWidth &&
                containerWidth > 0)
            {
                double clampedLevel = Math.Clamp((double)level, 0.0, 1.0);
                return clampedLevel * containerWidth;
            }
            return 0.0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
