using System.Globalization;

namespace Poot_Locker.Converters
{
    public class DeletedColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isDeleted && isDeleted)
                return Color.FromArgb("#2a1a1a"); // Dark red tint for deleted items
            return Color.FromArgb("#16213e"); // Normal dark blue
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
