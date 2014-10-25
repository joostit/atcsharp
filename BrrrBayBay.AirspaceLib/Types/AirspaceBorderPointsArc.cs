using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    class AirspaceBorderPointsArc : AirspaceBorder
    {

        public Coordinate PoinA { get; set; }

        public Coordinate PoinB { get; set; }

        public string VariableString { get; set; }

        public AirspaceBorderPointsArc()
        {

        }

        public AirspaceBorderPointsArc(string OpenAirCommand, string variableString)
        {
            VariableString = variableString;
        }

    }
}
