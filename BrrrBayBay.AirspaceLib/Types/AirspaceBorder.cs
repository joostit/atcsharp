using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BrrrBayBay.AirspaceLib.Types
{
    public abstract class AirspaceBorder
    {

        public static double MIN_LAT = -90d * Math.PI / 180;  // -PI/2
        public static double MAX_LAT = 90d * Math.PI / 180;   //  PI/2
        public static double MIN_LON = -180d * Math.PI / 180; // -PI
        public static double MAX_LON = 180d * Math.PI / 180;  //  PI

        public AirspaceBorder()
        {

        }

        /// <summary>
        /// Returns true if the point is within the specified view port
        /// </summary>
        /// <param name="minLon"></param>
        /// <param name="minLat"></param>
        /// <param name="maxLon"></param>
        /// <param name="maxLat"></param>
        /// <returns></returns>
        public abstract bool isInViewPort(double minLon, double minLat, double maxLon, double maxLat);

    }
}
