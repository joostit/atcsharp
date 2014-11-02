using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharp.Common
{
    public static class CoordinateConversion
    {

        private static char[] degMinSeparator = new char[] { ':' };

        /// <summary>
        /// Converts a string in D:MM.mm format tou a double value for degrees
        /// </summary>
        /// <param name="DegDecmin"></param>
        /// <returns></returns>
        public static double GetDoubleDegrees(string DegDecmin)
        {
            string[] splits = DegDecmin.Split(degMinSeparator);
            double degs = Convert.ToDouble(splits[0], CultureInfo.InvariantCulture);
            double mins = Convert.ToDouble(splits[1], CultureInfo.InvariantCulture);
            return degs + (mins / 60);
        }

        /// <summary>
        /// Returns the distance between two points in km
        /// </summary>
        /// <param name="lon1"></param>
        /// <param name="lat1"></param>
        /// <param name="lon2"></param>
        /// <param name="lat2"></param>
        /// <returns></returns>
        public static double GetDistanceBetweenCoordinates(double lon1, double lat1, double lon2, double lat2)
        {
            var R = 6371; // radius of earth in km
            var phi1 = lat1 * Math.PI / 180;
            var phi2 = lat2 * Math.PI / 180;
            var deltaPhi = (lat2 - lat1) * Math.PI / 180;
            var deltaLambda = (lon2 - lon1) * Math.PI / 180;

            var a = Math.Sin(deltaPhi / 2.0) * Math.Sin(deltaPhi / 2.0) +
                    Math.Cos(phi1) * Math.Cos(phi2) *
                    Math.Sin(deltaLambda / 2.0) * Math.Sin(deltaLambda / 2.0);
            var c = 2 * Math.Atan2(Math.Pow(a, 2), Math.Pow(1 - a, 2));

            var d = R * c;

            return d;
        }

        /// <summary>
        /// Converts nautical miles to kilometers
        /// </summary>
        /// <param name="nm"></param>
        /// <returns></returns>
        public static double NmtoKm(double nm)
        {
            return nm / 1.852;
        }

        /// <summary>
        /// Converts kilometers to nautical miles
        /// </summary>
        /// <param name="nm"></param>
        /// <returns></returns>
        public static double KmtoNm(double nm)
        {
            return nm * 1.852;
        }

    }


}
