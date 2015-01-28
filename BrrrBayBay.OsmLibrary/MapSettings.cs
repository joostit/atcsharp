using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.OsmLibrary
{
    [XmlRoot]
    public class MapSettings
    {
        [Description("Sets the size for the in-memory tile cache. Once loaded from disk, tiles are kept in cache for faster re-use.")]
        //[DefaultValue(512)]
        [Category("System")]
        [Browsable(true)]
        [XmlElement]
        public int TileCacheSize { get; set; }

        [Description("Sets the path where tile data is located. This can be either a directory or zip archive. (absolute or relative to the executable path)")]
        //[DefaultValue("MapTiles.zip")]
        [Category("System")]
        [Browsable(true)]
        [XmlElement]
        public string MapDataPath { get; set; }

        [Description("Sets where source of the tile data")]
        //[DefaultValue(TileSources.Archive)]
        [Category("System")]
        [Browsable(true)]
        [XmlElement]
        public TileSources TileSource { get; set; }

        [Description("Sets the initial latitude")]
        //[DefaultValue(52.270276)]
        [Category("Startup")]
        [Browsable(true)]
        [XmlElement]
        public double InitialLatitude { get; set; }

        [Description("Sets the initial longtitude")]
        //[DefaultValue(6.878486)]
        [Category("Startup")]
        [Browsable(true)]
        [XmlElement]
        public double InitialLongtitude { get; set; }

        [Description("Sets the initial zoom level")]
        //[DefaultValue(12)]
        [Category("Startup")]
        [Browsable(true)]
        [XmlElement]
        public int InitialZoomLevel { get; set; }

        [Description("Sets how many map tiles are drawn outside screen boundaries. A larger number improves user experience while dragging, but decreases performance")]
        //[DefaultValue(2)]
        [Category("System")]
        [Browsable(true)]
        [XmlElement]
        public int BufferOversizeTiles { get; set; }


        public MapSettings()
        {
            TileCacheSize = 512;
            MapDataPath = @"C:\Joost\Projects\ATCSharp\MapData";
            InitialLongtitude = 6.878486;
            InitialLatitude = 52.270276;
            InitialZoomLevel = 12;
            BufferOversizeTiles = 2;
            TileSource = TileSources.Files;
        }

        public override string ToString()
        {
            return "Map settings";
        }

    }
}
