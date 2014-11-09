using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class AirspaceBorderArc : AirspaceBorderSection
    {
        public double Radius { get; set; }

        public double AngleStart { get; set; }

        public double AngleEnd { get; set; }

        public bool ClockWise { get; set; }

        public LatLon Center { get; set; }

        public override LatLon StartPoint
        {
            get
            {
                // ToDo: Calculate real start point for border arc
                return Center;
            }
        }
        public override LatLon EndPoint
        {
            get
            {
                // ToDo: Calculate real endpoint for Border arc
                return Center;
            }
        }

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
