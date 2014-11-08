using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class LatLon
    {
        public double Lattitude { get; set; }
        public double Longtitude { get; set; }
        
        
        public LatLon()
        {

        }

        public LatLon(double lon, double lat)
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
