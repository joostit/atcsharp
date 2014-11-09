using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BrrrBayBay.AirspaceLib.Types
{
    public abstract class AirspaceBorderSection
    {

        public AirspaceBorderSection()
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

        /// <summary>
        /// Gets the starting coordinate of this section. Returns null if it doesn't have a starting coordinate
        /// </summary>
        public abstract LatLon StartPoint { get; }

        /// <summary>
        /// Gets the end coordinate of this section. Returns null if it doesn't have an end coordinate
        /// </summary>
        public abstract LatLon EndPoint { get; }

    }
}
