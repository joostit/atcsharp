using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.OsmLibrary
{
    public class TileImage
    {
        public TileDescriptor TileInfo { get; set; }

        public Image Tile { get; set; }

        public TileImage(TileDescriptor tileInfo, Image tile)
        {
            TileInfo = tileInfo;
            Tile = tile;
        }

        public TileImage()
        {

        }

        public override string ToString()
        {
            if (TileInfo != null)
            {
                return TileInfo.ToString() + "_HasImage=" + (Tile != null).ToString();
            }
            else
            {
                return base.ToString();
            }
        }
    }
}
