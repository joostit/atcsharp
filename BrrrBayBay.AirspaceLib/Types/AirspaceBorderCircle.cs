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

        public double Radius { get; set; }

        public AirspaceBorderCircle()
        {

        }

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
    }
}
