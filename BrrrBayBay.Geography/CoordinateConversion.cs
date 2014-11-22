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
        public static double GetDistanceBetweenCoordinates(LatLon Point1, LatLon point2)
        {
            double dDistance = Double.MinValue;
            double dLat1InRad = Point1.LatitudeRad;
            double dLong1InRad = Point1.LongitudeRad;
            double dLat2InRad = point2.LatitudeRad;
            double dLong2InRad = point2.LongitudeRad;

            double dLongitude = dLong2InRad - dLong1InRad;
            double dLatitude = dLat2InRad - dLat1InRad;

            // Intermediate result a.
            double a = Math.Pow(Math.Sin(dLatitude / 2.0), 2.0) +
                       Math.Cos(dLat1InRad) * Math.Cos(dLat2InRad) *
                       Math.Pow(Math.Sin(dLongitude / 2.0), 2.0);

            // Intermediate result c (great circle distance in Radians).
            double c = 2.0 * Math.Asin(Math.Sqrt(a));

            // Distance.
            // const Double kEarthRadiusMiles = 3956.0;
            const Double kEarthRadiusKms = 6376.5;
            dDistance = kEarthRadiusKms * c;

            return dDistance;
        }

        /// <summary>
        /// Returns the bearing in degrees
        /// </summary>
        /// <param name="ptFrom"></param>
        /// <param name="ptTo"></param>
        /// <returns></returns>
        public static double GetBearing(LatLon from, LatLon to, double? relativeTo = null)
        {
            double lat1 = from.LatitudeRad;
            double lon1 = from.LongitudeRad; 
            double lat2 = to.LatitudeRad;
            double lon2 = to.LongitudeRad;

            double dLon = lon2 - lon1;
            double y = Math.Sin(dLon) * Math.Cos(lat2);
            double x = Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(dLon);
            double bearing = ConvertFromRadians(Math.Atan2(y, x));  // This is the heading relative to 0, from -180 to 180

            if (bearing < 0) bearing += 360;

            if (relativeTo != null)
            {
                double relVal = relativeTo.Value;

                if (relVal > 180) relVal -= 360;

                bearing -= relVal;
                if (bearing > 180)
                {
                    bearing -= 360;
                }
            }

            return bearing;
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
            LatLon retVal;
            double dist = distance / 6371;
            double brng = ConvertToRadians(bearing);
            double lat1 = ConvertToRadians(start.Latitude);
            double lon1 = ConvertToRadians(start.Longtitude);

            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(dist) + Math.Cos(lat1) * Math.Sin(dist) * Math.Cos(brng));
            double a = Math.Atan2(Math.Sin(brng) * Math.Sin(dist) * Math.Cos(lat1), Math.Cos(dist) - Math.Sin(lat1) * Math.Sin(lat2));
            double lon2 = lon1 + a;
            lon2 = (lon2 + 3 * Math.PI) % (2 * Math.PI) - Math.PI;
            retVal = new LatLon(ConvertFromRadians(lon2), ConvertFromRadians(lat2));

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


        public static double ConvertToRadians(double angleDeg)
        {
            return (Math.PI / 180) * angleDeg;
        }

        public static double ConvertFromRadians(double angleRad)
        {
            return angleRad / (Math.PI / 180);
        }


    }


}
