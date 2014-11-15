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

            double bndlonmin = minMaxPoints[0].Longtitude < minMaxPoints[1].Longtitude ? minMaxPoints[0].Longtitude : minMaxPoints[1].Longtitude;
            double bndlatmin = minMaxPoints[0].Latitude < minMaxPoints[1].Latitude ? minMaxPoints[0].Latitude : minMaxPoints[1].Latitude;

            double bndlonmax = minMaxPoints[0].Longtitude > minMaxPoints[1].Longtitude ? minMaxPoints[0].Longtitude : minMaxPoints[1].Longtitude;
            double bndlatmax = minMaxPoints[0].Latitude > minMaxPoints[1].Latitude ? minMaxPoints[0].Latitude : minMaxPoints[1].Latitude;

            // UpperLeft point
            if( (bndlonmin > minLon) && (bndlonmin < maxLon ) &&
                (bndlatmin > minLat) && (bndlatmin < maxLat))
            {
                return true;
            }

            // UpperRight point
            if ((bndlonmax > minLon) && (bndlonmax < maxLon) &&
                (bndlatmin > minLat) && (bndlatmin < maxLat))
            {
                return true;
            }

            // LowerLeft point
            if ((bndlonmin > minLon) && (bndlonmin < maxLon) &&
                (bndlatmax > minLat) && (bndlatmax < maxLat))
            {
                return true;
            }

            // LowerRight point
            if ((bndlonmax > minLon) && (bndlonmax < maxLon) &&
                (bndlatmax > minLat) && (bndlatmax < maxLat))
            {
                return true;
            }


            return false;
        }


        /// <summary>
        /// Retrus the two bounding coordinates in an array. The first element is the upperleft point, the secend the lower right point
        /// </summary>
        /// <param name="distance">distance in km</param>
        /// <returns></returns>
        public LatLon[] BoundingCoordinates(double distance)
        {

            if (distance < 0d)
                throw new Exception("Distance cannot be less than 0");

            LatLon left = CoordinateConversion.GetDestination(Center, 270, Radius);
            LatLon upper = CoordinateConversion.GetDestination(Center, 360, Radius);
            LatLon right = CoordinateConversion.GetDestination(Center, 90, Radius);
            LatLon bottom = CoordinateConversion.GetDestination(Center, 180, Radius);

            return new LatLon[]
            {
                new LatLon(left.Longtitude, upper.Latitude),
                new LatLon(right.Longtitude, bottom.Latitude)
            };
        }

    }
}
