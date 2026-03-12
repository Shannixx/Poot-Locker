using System.Globalization;

namespace Poot_Locker.Converters
{
    public class RoleColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string role && role == "Admin")
                return Color.FromArgb("#e94560"); // Red for admin
            return Color.FromArgb("#0f3460"); // Blue for regular user
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
