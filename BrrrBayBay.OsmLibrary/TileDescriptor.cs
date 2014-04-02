using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.OsmLibrary
{
    public class TileDescriptor
    {
        public int Zoom { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public TileDescriptor(int zoom, int x, int y)
        {
            Zoom = zoom;
            X = x;
            Y = y;
        }

        public TileDescriptor()
        {

        }

        public override string ToString()
        {
            return Zoom.ToString() + "/" + X.ToString() + "/" + Y.ToString();
        }


        public override bool Equals(object obj)
        {
            return this.GetHashCode() == obj.GetHashCode();
        }


        public override int GetHashCode()
        {
            return (Zoom * 100000000) + (X * 10000) + Y;
        }
    }
}
