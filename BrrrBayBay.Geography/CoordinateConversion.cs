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

        public static double EarthRadius = 6371;

        public static double MIN_LAT_RAD = -90d * Math.PI / 180;  // -PI/2
        public static double MAX_LAT_RAD = 90d * Math.PI / 180;   //  PI/2
        public static double MIN_LON_RAD = -180d * Math.PI / 180; // -PI
        public static double MAX_LON_RAD = 180d * Math.PI / 180;  //  PI


        /// <summary>
        /// Converts a string in D:MM.mm format to a double value for degrees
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
            var phi1 = lat1 * Math.PI / 180;
            var phi2 = lat2 * Math.PI / 180;
            var deltaPhi = (lat2 - lat1) * Math.PI / 180;
            var deltaLambda = (lon2 - lon1) * Math.PI / 180;

            var a = Math.Sin(deltaPhi / 2.0) * Math.Sin(deltaPhi / 2.0) +
                    Math.Cos(phi1) * Math.Cos(phi2) *
                    Math.Sin(deltaLambda / 2.0) * Math.Sin(deltaLambda / 2.0);
            var c = 2 * Math.Atan2(Math.Pow(a, 2), Math.Pow(1 - a, 2));

            var d = EarthRadius * c;

            return d;
        }

        /// <summary>
        /// Returns the bearing in degrees
        /// </summary>
        /// <param name="ptFrom"></param>
        /// <param name="ptTo"></param>
        /// <returns></returns>
        public static double getBearing(LatLon ptFrom, LatLon ptTo)
        {
            // ToDo: Test this. (Untested!)
            var y = Math.Sin(ptTo.Longtitude - ptFrom.Longtitude) * Math.Cos(ptTo.Lattitude);
            var x = Math.Cos(ptFrom.Lattitude) * Math.Sin(ptTo.Lattitude) -
                    Math.Sin(ptFrom.Lattitude) * Math.Cos(ptTo.Lattitude) * Math.Cos(ptTo.Longtitude - ptFrom.Longtitude);
            var brng = Math.Atan2(y, x) * (180.0 / Math.PI);
            return brng;
        }


        /// <summary>
        /// Gets the destination coordinate, given the start point, bearing and distance
        /// </summary>
        /// <param name="start"></param>
        /// <param name="bearing"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static LatLon GetDestination(LatLon start, double bearing, double distance)
        {
            // ToDo: test this (Untested!)
            LatLon retVal = new LatLon();
            double bearingRad = bearing / (180 / Math.PI);
            retVal.Lattitude = Math.Asin(Math.Sin(start.Lattitude) * Math.Cos(distance / EarthRadius) +
                    Math.Cos(start.Lattitude) * Math.Sin(distance / EarthRadius) * Math.Cos(bearingRad));
            retVal.Longtitude = start.Longtitude + Math.Atan2(Math.Sin(bearingRad) * Math.Sin(distance / EarthRadius) * Math.Cos(start.Lattitude),
                                     Math.Cos(distance / EarthRadius) - Math.Sin(start.Lattitude) * Math.Sin(retVal.Lattitude));
            return retVal;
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
