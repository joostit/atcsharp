using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BrrrBayBay.ATCSharpMain.ValueConverters
{
    public class AltitudeConverter : IValueConverter
    {

        private const double feetToMeters = 0.3048;
        public static AltitudeUnits AltitudeUnits = AltitudeUnits.Meters;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            float feetValue;
            if (value == null) return "-";

            try
            {
                feetValue = (float)System.Convert.ToDouble(value);
            }
            catch (Exception)
            {
                feetValue = 0;
            }

            switch (AltitudeUnits)
            {
                case AltitudeUnits.Feet:
                    return Math.Round(feetValue).ToString("###,##0") + " ft";

                case AltitudeUnits.Meters:
                    return Math.Round(feetValue * feetToMeters).ToString("###,##0") + " m";
                default:
                    throw new InvalidOperationException("Unknown altitude mode");
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
