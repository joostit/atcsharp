using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public  class Airspace
    {
        public AirspaceTypes AirspaceType { get; set; }

        public List<AirspaceBorderSection> BorderSections { get; set; }

        public string Name { get; set; }

        public string Ceiling { get; set; }

        public string Floor { get; set; }

        public Airspace()
        {
            Name = "";
            AirspaceType = AirspaceTypes.Unknown;
            BorderSections = new List<AirspaceBorderSection>();
            Ceiling = "";
            Floor = "";
        }

        public override string ToString()
        {
            if (Name == null)
            {
                return base.ToString();
            }
            else
            {
                return Name + " (" + AirspaceType.ToString() + ")";
            }
        }


        /// <summary>
        /// Returns if this airspace is within the specified viewport
        /// </summary>
        /// <param name="minLon"></param>
        /// <param name="minLat"></param>
        /// <param name="maxLon"></param>
        /// <param name="maxLat"></param>
        /// <returns></returns>
        public bool IsInViewport(double minLon, double minLat, double maxLon, double maxLat)
        {
            bool retVal = false;
            // ToDo: Add more intelligent determination algorithm, using point-in-polygon.
            foreach (AirspaceBorderSection b in BorderSections)
            {
                if (b.isInViewPort(minLon, minLat, maxLon, maxLat))
                {
                    retVal = true;
                    break;
                }
            }
            return retVal;
        }
    }
}
