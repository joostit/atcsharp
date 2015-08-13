using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.Geography
{
    public static class DistanceUtils
    {

        public static string getLengthString(double lengthM)
        {
            double km = lengthM / 1000.0;
            if (km >= 1) return km.ToString() + " km";
            else return lengthM + " m";
        }

    }
}
