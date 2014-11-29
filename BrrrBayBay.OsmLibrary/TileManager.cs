using ICSharpCode.SharpZipLib.Zip;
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

        private ZipFile tilesArchive;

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

        public void initialize()
        {
            if (Settings.TileSource == TileSources.Archive)
            {
                var fs = new FileStream(Settings.MapDataPath, FileMode.Open, FileAccess.Read);
                tilesArchive = new ZipFile(fs);
            }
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
                if (Settings.TileSource == TileSources.Archive && tilesArchive == null) return null;

                Image loadedImage = null;
                TileImage cachedImage;
                // First try to get the image from cache
                cachedImage = cache.tryGetFromCache(tileInfo);

                if (cachedImage != null)
                {
                    return cachedImage.Tile;
                }
                else
                {
                    loadedImage = loadTileImageFromDisk(tileInfo);
                    cache.addToCache(new TileImage(tileInfo, loadedImage));
                    return loadedImage;
                }
            }
        }


        private Image loadTileImageFromDisk(TileDescriptor tileInfo)
        {
            string filePath = GetTileFileName(tileInfo);

            Image retVal = null;
            switch (Settings.TileSource)
            {
                case TileSources.Files:
                    if (File.Exists(filePath))
                    {
                        retVal = new Bitmap(filePath);
                    }
                    else
                    {
                        retVal = new Bitmap(Utils.TileSize, Utils.TileSize);
                    }
                    break;

                case TileSources.Archive:
                    retVal = getImageFromArchive(filePath);
                    break;
            }
            
            return retVal;
        }


        private Image getImageFromArchive(string filePath)
        {
            var ze = tilesArchive.GetEntry(filePath);
            if (ze == null)
            {
                return new Bitmap(Utils.TileSize, Utils.TileSize);
            }

            using (var stream = tilesArchive.GetInputStream(ze))
            {
                try
                {
                    return new Bitmap(stream);
                }
                catch
                {
                    return null;
                }
            }
        }

        private string GetTileFileName(TileDescriptor tileInfo)
        {
            switch (Settings.TileSource)
            {
                case TileSources.Files:
                    return Path.Combine(Settings.MapDataPath, tileInfo.Zoom.ToString(), tileInfo.X.ToString(), tileInfo.Y.ToString() + ".png");
                case TileSources.Archive:
                    return tileInfo.Zoom.ToString() + "/" + tileInfo.X.ToString() + "/" + tileInfo.Y.ToString() + ".png";
                default:
                    throw new NotSupportedException("Tile Source not supported");
            }
            
        }

        public bool isValidZoom(int zoomLevel)
        {
            string levelDir;

            switch (Settings.TileSource)
            {
                case TileSources.Files:
                    levelDir = Path.Combine(Settings.MapDataPath, zoomLevel.ToString());
                    return Directory.Exists(levelDir);

                case TileSources.Archive:
                    if (tilesArchive == null)
                    {
                        return ((zoomLevel < 16) && (zoomLevel > 3));
                    }
                    levelDir = zoomLevel.ToString() + "/";
                    var ze = tilesArchive.GetEntry(levelDir);
                    return ze != null;

                default:
                    throw new NotSupportedException("Tile Source not supported");
            }
            
        }
    }
}
