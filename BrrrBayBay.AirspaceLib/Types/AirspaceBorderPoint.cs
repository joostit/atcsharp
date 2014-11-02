using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class AirspaceBorderPoint : AirspaceBorder
    {
        public Coordinate Point { get; set; }

        public AirspaceBorderPoint()
        {

        }

        public AirspaceBorderPoint(Coordinate point)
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
            // ToDo: Implement
            return true;
        }

    }
}
