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
        public static double getBearing(LatLon ptFrom, LatLon ptTo)
        {
            var dLon = ptTo.LongitudeRad - ptFrom.LongitudeRad;
            var dPhi = Math.Log(Math.Tan(ptTo.LatitudeRad / 2 + Math.PI / 4) / Math.Tan(ptFrom.LatitudeRad) / 2 + Math.PI / 4);
            if (Math.Abs(dLon) > Math.PI)
            {
                dLon = dLon > 0 ? -(2 * Math.PI - dLon) : (2 * Math.PI + dLon);
            }
            return ToBearing(Math.Atan2(dLon, dPhi));
        }

        public static double ToBearing(double radians)
        {
            // convert radians to degrees (as bearing: 0...360)
            return (ConvertFromRadians(radians) + 360) % 360;
        }

        static Double degToRad = Math.PI / 180.0;

        static public Double getBearingInitial(Double lat1, Double long1, Double lat2, Double long2)
        {
            return (getbearing(lat1, long1, lat2, long2) + 360.0) % 360;
        }

        static public Double getBearingFinal(Double lat1, Double long1, Double lat2, Double long2)
        {
            return (getbearing(lat2, long2, lat1, long1) + 180.0) % 360;
        }

        static private Double getbearing(Double lat1, Double long1, Double lat2, Double long2)
        {
            Double phi1 = lat1 * degToRad;
            Double phi2 = lat2 * degToRad;
            Double lam1 = long1 * degToRad;
            Double lam2 = long2 * degToRad;

            return Math.Atan2(Math.Sin(lam2 - lam1) * Math.Cos(phi2),
                Math.Cos(phi1) * Math.Sin(phi2) - Math.Sin(phi1) * Math.Cos(phi2) * Math.Cos(lam2 - lam1)
            ) * 180 / Math.PI;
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
