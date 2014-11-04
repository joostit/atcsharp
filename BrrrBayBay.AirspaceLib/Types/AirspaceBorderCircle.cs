using BrrrBayBay.ATCSharp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    class AirspaceBorderCircle : AirspaceBorder
    {

        public Coordinate Center { get; set; }

        /// <summary>
        /// Gets or sets the radius in km
        /// </summary>
        public double Radius { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radius">The radius in km</param>
        public AirspaceBorderCircle(Coordinate center, double radius)
        {
            this.Center = center;
            this.Radius = radius;
        }

        public override string ToString()
        {
            if (Center != null)
            {
                return "Circle: " + Center.ToString() + " Radius = " + Radius.ToString();
            }
            else
            {
                return base.ToString();
            }
        }

        public override bool isInViewPort(double minLon, double minLat, double maxLon, double maxLat)
        {
            Coordinate[] minMaxPoints = BoundingCoordinates(Radius);

            if ((minMaxPoints[0].Longtitude > minLon)
                && (minMaxPoints[1].Longtitude < maxLon)
                && (minMaxPoints[0].Lattitude > minLat)
                && (minMaxPoints[1].Lattitude > maxLat))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// Retrus the two bounding coordinates in an array. The first element is the minimum point, the secend the maximum point
        /// </summary>
        /// <param name="distance">distance in km</param>
        /// <returns></returns>
        public Coordinate[] BoundingCoordinates(double distance)
        {

            if (distance < 0d)
                throw new Exception("Distance cannot be less than 0");

            // angular distance in radians on a great circle
            double radDist = distance / 6371.0;

            double radLat = Center.Lattitude * Math.PI / 180;
            double radLon = Center.Longtitude * Math.PI / 180;

            double minLat = radLat - radDist;
            double maxLat = radLon + radDist;

            double minLon, maxLon;
            if (minLat > MIN_LAT && maxLat < MAX_LAT)
            {
                double deltaLon = Math.Asin(Math.Sin(radDist) /
                    Math.Cos(radLat));
                minLon = radLon - deltaLon;
                if (minLon < MIN_LON) minLon += 2d * Math.PI;
                maxLon = radLon + deltaLon;
                if (maxLon > MAX_LON) maxLon -= 2d * Math.PI;
            }
            else
            {
                // a pole is within the distance
                minLat = Math.Max(minLat, MIN_LAT);
                maxLat = Math.Min(maxLat, MAX_LAT);
                minLon = MIN_LON;
                maxLon = MAX_LON;
            }

            return new Coordinate[]
            {
                new Coordinate(minLat  / Math.PI / 180, minLon  / Math.PI / 180),
                new Coordinate(maxLat / Math.PI / 180, maxLon  / Math.PI / 180)
            };
        }

    }
}
