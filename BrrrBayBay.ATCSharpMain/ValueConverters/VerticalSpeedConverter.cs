using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BrrrBayBay.ATCSharpMain.ValueConverters
{
    public class VerticalSpeedConverter : IValueConverter
    {

        private const double conversionValue = 0.00508;
        public static VerticalSpeedUnits AltitudeUnits = VerticalSpeedUnits.MetersPerSecond;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            float rawValue;
            if (value == null) return "-";

            try
            {
                rawValue = (float)System.Convert.ToInt32(value);
            }
            catch (Exception)
            {
                rawValue = 0;
            }

            string retVal = "";

            if (rawValue > 0) retVal += "+";

                switch (AltitudeUnits)
            {
                case VerticalSpeedUnits.FeetPerMinute:
                    retVal += Math.Round(rawValue).ToString() + " ft/min";
                    break;

                case VerticalSpeedUnits.MetersPerSecond:
                    retVal += Math.Round(rawValue * conversionValue, 2).ToString("0.00") + " m/s";
                    break;
                default:
                    throw new InvalidOperationException("Unknown altitude mode");
            }

            return retVal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
