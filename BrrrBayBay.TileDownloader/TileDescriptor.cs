using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.TileDownloader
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
    }
}
