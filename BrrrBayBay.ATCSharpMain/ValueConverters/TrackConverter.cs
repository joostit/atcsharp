using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BrrrBayBay.ATCSharpMain.ValueConverters
{
    public class TrackConverter : IValueConverter
    {


        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            float degreesValue;
            if (value == null) return "-";

            try
            {
                degreesValue = (float)System.Convert.ToDouble(value);
            }
            catch (Exception)
            {
                degreesValue = 0;
            }

            return Math.Round(degreesValue).ToString("000") + "°";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
