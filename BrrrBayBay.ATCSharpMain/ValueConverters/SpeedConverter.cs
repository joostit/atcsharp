using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BrrrBayBay.ATCSharpMain.ValueConverters
{
    public class SpeedConverter : IValueConverter
    {

        private const double knotsToKmh = 1.852;
        public static SpeedModes SpeedMode = SpeedModes.Kmh;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            float knotsValue;
            if (value == null) return "-";

            try
            {
                knotsValue = (float)System.Convert.ToDouble(value);
            }
            catch (Exception)
            {
                return "TYPE_ERROR";
            }

            switch (SpeedMode)
            {
                case SpeedModes.Knots:
                    return Math.Round(knotsValue).ToString() + " kn";

                case SpeedModes.Kmh:
                    return Math.Round(knotsValue * knotsToKmh).ToString() + " km/h";
                default:
                    throw new InvalidOperationException("Unknown speed mode");
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
              throw new NotImplementedException();
        }
    }
}
