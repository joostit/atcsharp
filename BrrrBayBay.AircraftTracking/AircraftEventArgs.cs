using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AircraftTracking
{

    public delegate void AircraftEventHandler(object sender, AircraftEventArgs e);

    public class AircraftEventArgs : EventArgs
    {
        public string ICAO24 { get; set; }

        public AircraftEventArgs()
        {

        }

        public AircraftEventArgs(string icao24)
        {
            this.ICAO24 = icao24;
        }
    }
}
