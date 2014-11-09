using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class AirspaceBorderPoint : AirspaceBorderSection
    {
        public LatLon Point { get; set; }

        public override LatLon StartPoint
        {
            get
            {
                return Point;
            }
        }
        public override LatLon EndPoint
        {
            get
            {
                return Point;
            }
        }

        public AirspaceBorderPoint()
        {

        }

        public AirspaceBorderPoint(LatLon point)
        {
            this.Point = point;
        }

        public override string ToString()
        {
            if (Point != null)
            {
                return "BorderPoint: " + Point.ToString();
            }
            else
            {
                return base.ToString();
            }
        }

        public override bool isInViewPort(double minLon, double minLat, double maxLon, double maxLat)
        {
            if((Point.Lattitude > minLat)
                && (Point.Lattitude < maxLat)
                && (Point.Longtitude > minLon)
                && (Point.Longtitude < maxLon))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
