using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.Geography
{
    public static class CoordinateConversion
    {

        private static char[] degMinSeparator = new char[] { ':' };


        public static double MIN_LAT_RAD = -90d * Math.PI / 180;  // -PI/2
        public static double MAX_LAT_RAD = 90d * Math.PI / 180;   //  PI/2
        public static double MIN_LON_RAD = -180d * Math.PI / 180; // -PI
        public static double MAX_LON_RAD = 180d * Math.PI / 180;  //  PI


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

        ///// <summary>
        ///// Returns the distance in miles or kilometers of any two
        ///// latitude / longitude points.
        ///// </summary>
        ///// <param name="pos1">Location 1</param>
        ///// <param name="pos2">Location 2</param>
        ///// <param name="unit">Miles or Kilometers</param>
        ///// <returns>Distance in the requested unit</returns>
        //public double HaversineDistance(LatLng pos1, LatLng pos2, DistanceUnit unit)
        //{
        //    double R = (unit == DistanceUnit.Miles) ? 3960 : 6371;
        //    var lat = (pos2.Latitude - pos1.Latitude).ToRadians();
        //    var lng = (pos2.Longitude - pos1.Longitude).ToRadians();
        //    var h1 = Math.Sin(lat / 2) * Math.Sin(lat / 2) +
        //                  Math.Cos(pos1.Latitude.ToRadians()) * Math.Cos(pos2.Latitude.ToRadians()) *
        //                  Math.Sin(lng / 2) * Math.Sin(lng / 2);
        //    var h2 = 2 * Math.Asin(Math.Min(1, Math.Sqrt(h1)));
        //    return R * h2;
        //}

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
