using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.OsmLibrary
{

    /// <summary>
    /// Manages the in-memory cache of map tilees. Instance members of this class are thread-safe.
    /// </summary>
    public class TileCache
    {

        private MapSettings Settings;

        private object syncLock = new object();

        /// <summary>
        /// List for keeping the last used tiles in order
        /// </summary>
        private List<TileImage> cache;

        public TileCache(MapSettings settings)
        {
            Settings = settings;
            cache = new List<TileImage>(Settings.TileCacheSize);
        }

        /// <summary>
        /// Tries to get an image from the cache. When successfull, the image is set to index 0 in the lastUsed list. Returns null if the image is unavailable
        /// </summary>
        /// <param name="tileInfo">The tile to search for</param>
        /// <returns>The tile image, or null if the image wasn't found</returns>
        public TileImage tryGetFromCache(TileDescriptor tileInfo)
        {
            lock (syncLock)
            {
                //TileImage tile = cache.Find(i => i.TileInfo.Equals(tileInfo));
                TileImage foundTile = null;
                foreach (TileImage cacheImg in cache)
                {
                    if ((cacheImg.TileInfo.Zoom == tileInfo.Zoom) &&
                        (cacheImg.TileInfo.X == tileInfo.X) &&
                        (cacheImg.TileInfo.Y == tileInfo.Y))
                    {
                        foundTile = cacheImg;
                        break;
                    }
                }

                if (foundTile != null)
                {
                    cache.Remove(foundTile);
                    cache.Insert(0, foundTile);
                    return foundTile;
                }
                else
                {
                    return null;
                }
            }
        }


        /// <summary>
        /// Adds the provided tile to the cache with lastUsed index zero (last used). Also trims the cache to MaxCacheSize
        /// </summary>
        /// <param name="tile"></param>
        public void addToCache(TileImage tile)
        {
            lock (syncLock)
            {
                cache.Insert(0, tile);
                while (cache.Count > Settings.TileCacheSize)
                {
                    cache.RemoveAt(Settings.TileCacheSize - 1);
                }
            }
        }

    }
}
