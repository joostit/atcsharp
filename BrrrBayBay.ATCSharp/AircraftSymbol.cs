using BrrrBayBay.AircraftTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharp
{
    public class AircraftSymbol
    {

        public Aircraft Aircraft { get; set; }

        public Boolean IsSelected { get; set; }

        public AircraftSymbol()
        {
        }

        public AircraftSymbol(Aircraft aircraft)
            : this()
        {
            this.Aircraft = aircraft;
        }
    }
}
