using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.OsmLibrary
{
    public class MapCursorChangedEventArgs : EventArgs
    {

        private double lontitude = 0;

        public double Lontitude
        {
            get { return lontitude; }
        }

        private double latitude = 0;

        public double Latitude
        {
            get { return latitude; }
        }

        private bool isValid = false;

        public bool IsValid
        {
            get { return isValid; }
        }

        public MapCursorChangedEventArgs()
        {
            isValid = false;
        }

        public MapCursorChangedEventArgs(double lon, double lat)
        {
            this.lontitude = lon;
            this.latitude = lat;
            isValid = true;
        }

    }
}
