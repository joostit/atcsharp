using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BrrrBayBay.ATCSharpMain.ValueConverters
{
    public class LatLonToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "";
            LatLon latlon = value as LatLon;
            if (value == null) throw new InvalidCastException("The LatLonToStringConverter needs a LatLon type object as input");

            return String.Format(CultureInfo.InvariantCulture, "N{0} , E {1}", Math.Round(latlon.Latitude, 5), Math.Round(latlon.Longtitude, 5));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
