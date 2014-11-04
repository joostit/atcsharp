using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class AirspaceBorderArc : AirspaceBorder
    {
        public double Radius { get; set; }

        public double AngleStart { get; set; }

        public double AngleEnd { get; set; }

        public bool ClockWise { get; set; }

        public Coordinate Center { get; set; }

        public AirspaceBorderArc()
        {

        }

        public override string ToString()
        {
            if (Center != null)
            {
                return "Arc: " + AngleStart.ToString() + " to " + AngleEnd.ToString();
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
