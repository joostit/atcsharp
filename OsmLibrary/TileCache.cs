using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmLibrary
{

    /// <summary>
    /// Manages the in-memory cache of map tilees. Instance members of this class are thread-safe.
    /// </summary>
    public class TileCache
    {

        /// <summary>
        /// Sets the number of last used tiles which are kept in memory
        /// </summary>
        public const int MaxCacheSize = 256;

        private object syncLock = new object();

        /// <summary>
        /// List for keeping the last used tiles in order
        /// </summary>
        private List<TileImage> cache = new List<TileImage>(MaxCacheSize);

        public TileCache()
        {

        }

        /// <summary>
        /// Tries to get an image from the cache. When successfull, the image is set to index 0 in the lastUsed list. Returns null if the image is unavailable
        /// </summary>
        /// <param name="tileInfo">The tile to search for</param>
        /// <returns>The tile image, or null if the image wasn't found</returns>
        public Image tryGetFromCache(TileDescriptor tileInfo)
        {
            lock (syncLock)
            {
                TileImage tile = cache.Find(i => i.TileInfo.Equals(tileInfo));

                if (tile != null)
                {
                    cache.Remove(tile);
                    cache.Insert(0, tile);
                    return tile.Tile;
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
                while (cache.Count > MaxCacheSize)
                {
                    cache.RemoveAt(MaxCacheSize - 1);
                }
            }
        }

    }
}
