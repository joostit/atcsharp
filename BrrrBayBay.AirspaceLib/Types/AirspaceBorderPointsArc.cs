using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    class AirspaceBorderPointsArc : AirspaceBorder
    {

        public Coordinate PointA { get; set; }

        public Coordinate PointB { get; set; }

        public Coordinate Center { get; set; }

        public bool ClockWise { get; set; }

        public AirspaceBorderPointsArc()
        {

        }

        public AirspaceBorderPointsArc(Coordinate pointA, Coordinate pointB, Coordinate center, bool clockWise)
        {
            this.PointA = pointA;
            this.PointB = pointB;
            this.Center = center;
            this.ClockWise = clockWise;
        }

        public override string ToString()
        {
            if (PointA != null && PointB != null & Center != null)
            {
                return "Arc from " + PointA.ToString() + " to " + PointB.ToString();
            }
            else
            {
                return base.ToString();
            }
        }

        public override bool isInViewPort(double minLon, double minLat, double maxLon, double maxLat)
        {
            // ToDo: Implement
            return false;
        }


    }
}
