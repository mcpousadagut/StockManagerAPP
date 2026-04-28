using System.Globalization;

namespace StockManagerAPP.Services
{
    public class RolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int rol = (int)value;
            return rol == 1 ? "Administrador" : "Usuario APP";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
