using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class AirspaceBorderCircle : AirspaceBorderSection
    {

        public LatLon Center { get; set; }

        /// <summary>
        /// Gets or sets the radius in km
        /// </summary>
        public double Radius { get; set; }

        public override LatLon StartPoint
        {
            get
            {
                return null;
            }
        }
        public override LatLon EndPoint
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radius">The radius in km</param>
        public AirspaceBorderCircle(LatLon center, double radius)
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
            LatLon[] minMaxPoints = BoundingCoordinates(Radius);
            return true;

            // TODO: Fix this. BoundingCoordinates doesn't seem to work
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
        public LatLon[] BoundingCoordinates(double distance)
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
            if (minLat > CoordinateConversion.MIN_LAT_RAD && maxLat < CoordinateConversion.MAX_LAT_RAD)
            {
                double deltaLon = Math.Asin(Math.Sin(radDist) /
                    Math.Cos(radLat));
                minLon = radLon - deltaLon;
                if (minLon < CoordinateConversion.MIN_LON_RAD) minLon += 2d * Math.PI;
                maxLon = radLon + deltaLon;
                if (maxLon > CoordinateConversion.MAX_LON_RAD) maxLon -= 2d * Math.PI;
            }
            else
            {
                // a pole is within the distance
                minLat = Math.Max(minLat, CoordinateConversion.MIN_LAT_RAD);
                maxLat = Math.Min(maxLat, CoordinateConversion.MAX_LAT_RAD);
                minLon = CoordinateConversion.MIN_LON_RAD;
                maxLon = CoordinateConversion.MAX_LON_RAD;
            }

            return new LatLon[]
            {
                new LatLon(minLat / Math.PI / 180, minLon / Math.PI / 180),
                new LatLon(maxLat / Math.PI / 180, maxLon / Math.PI / 180)
            };
        }

    }
}
