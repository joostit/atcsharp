using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.OsmLibrary
{
    [XmlRoot]
    public class MapSettings
    {
        [XmlElement]
        public int TileCacheSize { get; set; }

        [XmlElement]
        public string MapDataPath { get; set; }

        [XmlElement]
        public TileSources TileSource { get; set; }

        [XmlElement]
        public double InitialLattitude { get; set; }

        [XmlElement]
        public double InitialLongtitude { get; set; }

        [XmlElement]
        public int InitialZoomLevel { get; set; }

        [XmlElement]
        public int BufferOversizeTiles { get; set; }


        public MapSettings()
        {
            TileCacheSize = 256;
            MapDataPath = @"Mapdata";
            InitialLongtitude = 6.878486;
            InitialLattitude = 52.270276;
            InitialZoomLevel = 12;
            BufferOversizeTiles = 2;
            TileSource = TileSources.Archive;
        }

    }
}
