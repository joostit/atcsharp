using BrrrBayBay.AirspaceLib.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib
{
    public class AirspaceCollection : IEnumerable<Airspace>
    {

        private List<Airspace> airspaces = new List<Airspace>();


        public void Add(Airspace airspace)
        {
            airspaces.Add(airspace);
        }


        public override string ToString()
        {
            if (airspaces != null)
            {
                return airspaces.Count.ToString() + " Airspaces.";
            }
            else
            {
                return base.ToString();
            }
        }


        public IEnumerator<Airspace> GetEnumerator()
        {
            return airspaces.GetEnumerator(); 
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return airspaces.GetEnumerator();
        }
    }
}
