using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharp
{
    public class AircraftSelectedEventArgs : EventArgs
    {

        /// <summary>
        /// Gets the ICAO24 ID for the selected aircraft, or null when there isn't a selection
        /// </summary>
        public string ICAO24 { get; set; }

        /// <summary>
        /// Returns true when a selection is available
        /// </summary>
        public bool HasSelectection
        {
            get
            {
                return ICAO24 != null;
            }
        }

        public AircraftSelectedEventArgs()
        {
            ICAO24 = null;
        }

        public AircraftSelectedEventArgs(string icao24)
        {
            ICAO24 = icao24;
        }

    }
}
