using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class Coordinate
    {
        public double Lattitude { get; set; }
        public double Longtitude { get; set; }
        
        
        public Coordinate()
        {

        }

        public Coordinate(double lon, double lat)
        {
            Lattitude = lat;
            Longtitude = lon;
        }

        public override string ToString()
        {
            return Lattitude.ToString(CultureInfo.InvariantCulture) + ", " + Longtitude.ToString(CultureInfo.InvariantCulture);
        }

    }
}
