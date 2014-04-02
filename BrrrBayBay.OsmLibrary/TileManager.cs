using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrrrBayBay.OsmLibrary
{
    /// <summary>
    /// Manages the map tiles on disk and in-memory.
    /// </summary>
    public class TileManager
    {
        private MapSettings Settings;

        public TileUtils Utils { get; private set; }

        /// <summary>
        /// In-memory cache of the tiles
        /// </summary>
        private TileCache cache;

        private object syncLock = new object();

        public TileManager(MapSettings settings)
        {
            Settings = settings;
            Utils = new TileUtils();
            cache = new TileCache(settings);
        }

        /// <summary>
        /// Returns the tile with the specified description either form cache or from disk. Returns null if the tile is unavailable
        /// </summary>
        /// <param name="x">The X coordinate of the tile</param>
        /// <param name="y">the Y coordinate of the tile</param>
        /// <param name="zoom">The zoom level for the coordinate</param>
        /// <returns>The tile image or null of the tile wasn't found</returns>
        public Image getTile(int zoom, int x, int y)
        {
            return getTile(new TileDescriptor(zoom, x, y));
        }

        /// <summary>
        /// Returns the tile with the specified description either form cache or from disk. Returns null if the tile is unavailable
        /// </summary>
        /// <param name="tileInfo">The tile to get</param>
        /// <returns>The tile image or null of the tile wasn't found</returns>
        public Image getTile(TileDescriptor tileInfo)
        {
            lock (syncLock)
            {
                Image retVal = null;

                // First try to get the image from cache
                retVal = cache.tryGetFromCache(tileInfo);

                if (retVal == null)
                {
                    if (getTileExistsOnDisk(tileInfo))
                    {
                        retVal = loadTileImageFromDisk(tileInfo);
                        cache.addToCache(new TileImage(tileInfo, retVal));
                    }
                    else
                    {
                        // Could throw an exception, but returning null is faster.
                        // throw new KeyNotFoundException("Map tile " + tileInfo.ToString() + " not found on disk.");
                    }
                }
                return retVal;
            }
        }

        private bool getTileExistsOnDisk(TileDescriptor tile)
        {
            string tileFile = GetTileFileName(tile);
            return File.Exists(tileFile);
        }

        private Image loadTileImageFromDisk(TileDescriptor tileInfo)
        {
            string filePath = GetTileFileName(tileInfo);
            Image retVal = new Bitmap(filePath);
            return retVal;
        }

        private string GetTileFileName(TileDescriptor tileInfo)
        {
            return Path.Combine(Settings.MapDataPath, tileInfo.Zoom.ToString(), tileInfo.X.ToString(), tileInfo.Y.ToString() + ".png");
        }

        public bool isValidZoom(int zoomLevel)
        {
            string levelDir = Path.Combine(Settings.MapDataPath, zoomLevel.ToString());
            return Directory.Exists(levelDir);
        }
    }
}
