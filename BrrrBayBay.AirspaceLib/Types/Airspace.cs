using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Types
{
    public class Airspace
    {
        public AirspaceTypes AirspaceType { get; set; }

        public List<AirspaceBorder> Points { get; set; }

        public string Name { get; set; }

        public string Ceiling { get; set; }

        public string Floor { get; set; }

        public Airspace()
        {
            Name = "";
            AirspaceType = AirspaceTypes.Unknown;
            Points = new List<AirspaceBorder>();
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

    }
}
