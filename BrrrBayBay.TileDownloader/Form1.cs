using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BrrrBayBay.TileDownloader
{
    public partial class Form1 : Form
    {
        private bool skipExistingFiles = true;

        private const int downloadAllTilesUpToZoomLevel = 7;

        private const int downloadPauseInterval = 40;

        private const int downloadPauzeTimeMs = 2000;

        private volatile int downloadCounter = 0;

        private volatile int currentZoomLevelDownloadCounter = 0;

        private volatile int failedFiles = 0;

        private const int maxDownloadThreads = 8;

        private volatile TileDescriptor lastTile = null;

        private int minZoomLevel = 0;

        private int maxZoomLevel = 15;

        private double upperLeftLongtitude = 3.0;

        private double upperLeftLattitude = 54.0;

        private double lowerRightLongtitude = 9.0;

        private double lowerRightLattitude = 50.0;

        private volatile TileDescriptor upperLeftTile = new TileDescriptor(7, 64, 41);

        private volatile TileDescriptor lowerRightTile = new TileDescriptor(7, 67, 43);

        private volatile List<Thread> downloadThreadList = new List<Thread>();

        private volatile object lastTileLock = new object();

        private volatile Boolean run = true;

        private const string CacheFolder = @"TileCache";

        private const string TileUrlFormat = @"http://openmapsurfer.uni-hd.de/tiles/roads/x={1}&y={2}&z={0}";

        private static string UserAgent { get; set; }

        private volatile int filesLeftForZoomLevel = 0;

        private Thread downloadManagerThread;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            maxLevelLabel.Text = "of " + maxZoomLevel.ToString();           
        }


        private void doDownload(object na)
        {
            int currentZoomLevel = minZoomLevel;
            

            addToLog("Starting downloads");

            while (run && currentZoomLevel <= maxZoomLevel)
            {

                filesLeftForZoomLevel = applyCurrentZoomLevel(currentZoomLevel);

                int numThreads = maxDownloadThreads < filesLeftForZoomLevel ? maxDownloadThreads : filesLeftForZoomLevel;
                addToLog("Starting download of zoom level " + currentZoomLevel.ToString() + " (" + filesLeftForZoomLevel.ToString() + " files) on " + numThreads.ToString() + " threads.");

                downloadThreadList = new List<Thread>();

                for (int i = 0; i < numThreads; i++)
                {
                    Thread downloader = new Thread(downloadThreadMethod);
                    downloader.Name = "DownloaderThread" + i.ToString();
                    downloader.IsBackground = true;
                    downloadThreadList.Add(downloader);
                    downloader.Start(i);
                }

                foreach (Thread thr in downloadThreadList)
                {
                    thr.Join();
                }

                addToLog("Finished downloading zoom level " + currentZoomLevel.ToString() + ".");
                currentZoomLevel++;
                
                lastTile = null;
            }

            addToLog("Finished all downloads. (Downloaded " + downloadCounter.ToString() + " files, " + failedFiles.ToString() + " failed)");
        }


        private int applyCurrentZoomLevel(int zoomLevel)
        {
            if (zoomLevel > downloadAllTilesUpToZoomLevel)
            {
                upperLeftTile = new TileDescriptor();
                upperLeftTile.X = (int)Math.Floor(GetTileX(upperLeftLongtitude, zoomLevel));
                upperLeftTile.Y = (int)Math.Floor(GetTileY(upperLeftLattitude, zoomLevel));
                upperLeftTile.Zoom = zoomLevel;

                lowerRightTile = new TileDescriptor();
                lowerRightTile.X = (int)Math.Floor(GetTileX(lowerRightLongtitude, zoomLevel));
                lowerRightTile.Y = (int)Math.Floor(GetTileY(lowerRightLattitude, zoomLevel));
                upperLeftTile.Zoom = zoomLevel;
            }
            else
            {
                upperLeftTile = new TileDescriptor();
                upperLeftTile.X = 0;
                upperLeftTile.Y = 0;
                upperLeftTile.Zoom = zoomLevel;

                lowerRightTile = new TileDescriptor();
                lowerRightTile.X = (int) Math.Pow(2, zoomLevel) - 1;
                lowerRightTile.Y = (int)Math.Pow(2, zoomLevel) - 1;
                upperLeftTile.Zoom = zoomLevel;
            }

            int totalTiles = ((lowerRightTile.X - upperLeftTile.X) + 1) * ((lowerRightTile.Y - upperLeftTile.Y) + 1);

            this.Invoke(new MethodInvoker(delegate()
            {
                currentLevelBox.Text = zoomLevel.ToString();
                totalCountLabel.Text = " of " + totalTiles.ToString() + " left.";
                currentZoomLevelDownloadCounter = 0; 
                downloadCountBox.Text = currentZoomLevelDownloadCounter.ToString();
            }));

            return totalTiles;
        }


        private void downloadThreadMethod(object threadNumber)
        {
            int threadId = (int) threadNumber;
            addToLog("Thread " + threadNumber.ToString() + " started.");

            int retryCount = 0;
            TileDescriptor nextTile = getNextTile();
            while (run && (nextTile != null))
            {
                try
                {
                    downloadSingleTile(nextTile);
                    incrementDownloadCount();
                    nextTile = getNextTile();
                }
                catch (Exception exc)
                {
                    retryCount++;
                    if (retryCount > 1)
                    {
                        addToLog("Thread " + threadNumber.ToString() + ": Could not download tile " + nextTile.ToString() + ": " + exc.Message);
                        nextTile = getNextTile();
                        failedFiles++;
                    }
                }
            }

            addToLog("Thread " + threadNumber.ToString() + " finished.");
        }



        private void incrementDownloadCount()
        {
            downloadCounter++;
            currentZoomLevelDownloadCounter++;

            this.Invoke(new MethodInvoker(delegate()
            {
                downloadCountBox.Text = currentZoomLevelDownloadCounter.ToString();
            }));
        }


        private TileDescriptor getNextTile()
        {
            TileDescriptor retVal = null;

            lock (lastTileLock)
            {

                bool findAnother = true;

                int skipped = 0;

                while (findAnother)
                {
                    int newX;
                    int newY;

                    if (lastTile == null)
                    {
                        lastTile = new TileDescriptor(upperLeftTile.Zoom, upperLeftTile.X, upperLeftTile.Y);    // For first run only
                    }
                    else
                    {
                        newX = lastTile.X + 1;
                        newY = lastTile.Y;

                        if (newX > lowerRightTile.X)
                        {
                            newX = upperLeftTile.X;
                            newY = lastTile.Y + 1;

                            if (newY > lowerRightTile.Y)
                            {
                                return null;
                            }
                        }

                        lastTile.X = newX;
                        lastTile.Y = newY;
                    }

                    if (skipExistingFiles)
                    {
                        findAnother = tileExistsOnDisk(new TileDescriptor(lastTile.Zoom, lastTile.X, lastTile.Y));
                        if (findAnother)
                        {
                            skipped++;
                        }
                        else
                        {
                            if (skipped > 0)
                            {
                                filesLeftForZoomLevel -= skipped;
                                this.Invoke(new MethodInvoker(delegate()
                                {
                                    totalCountLabel.Text = "of " + filesLeftForZoomLevel.ToString() + " left.";
                                }));
                            }

                        }
                    }
                    else
                    {
                        findAnother = false;

                    }
                }

                // As a courtesy for the tile server, wait once in a while
                if ((downloadCounter != 0) && (downloadCounter % downloadPauseInterval == 0))
                {
                    Thread.Sleep(downloadPauzeTimeMs);
                }
                retVal = new TileDescriptor(lastTile.Zoom, lastTile.X, lastTile.Y);
            }

            return retVal;
        }


        private bool tileExistsOnDisk(TileDescriptor tile)
        {
            string tileFile = GetCacheFileName(tile);
            return File.Exists(tileFile);
        }


        private void downloadSingleTile(TileDescriptor tile)
        {
            Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, TileUrlFormat, tile.Zoom, tile.X, tile.Y));
            string cacheFileName = GetCacheFileName(tile);
            Image img = downloadImageFromWeb(uri.ToString());

            Directory.CreateDirectory(Path.GetDirectoryName(cacheFileName));
            img.Save(cacheFileName);
            img.Dispose();
        }


        private Image downloadImageFromWeb(string url)
        {
            Image img = null;
            HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);
            HttpWebResponse httpWebReponse = (HttpWebResponse)httpWebRequest.GetResponse();
            Stream stream = httpWebReponse.GetResponseStream();
            img = Image.FromStream(stream);
            stream.Dispose();
            return img;
        }


        private static string GetCacheFileName(TileDescriptor tile)
        {
            return Path.Combine(CacheFolder, tile.Zoom.ToString(), tile.X.ToString(), tile.Y.ToString() + ".png");
        }


        private void addToLog(string line)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate()
                    {
                        addToLog(line);
                    }));
                    return;
                }

                logBox.AppendText(line + "\n");
            }
            catch (InvalidOperationException exc) { }   // Occurs when closing the Form
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            run = false;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            startButton.Enabled = false;

            downloadManagerThread = new Thread(doDownload);
            downloadManagerThread.IsBackground = true;
            downloadManagerThread.Name = "DownloadManager";
            downloadManagerThread.Start();
        }


        /// <summary>Returns the tile index along the X axis for the specified longitude.</summary>
        /// <param name="longitude">The longitude coordinate.</param>
        /// <param name="zoom">The zoom level of the desired tile index.</param>
        /// <returns>The tile index along the X axis.</returns>
        /// <remarks>The longitude is not checked to be valid and, therefore, the output may not be a valid index.</remarks>
        internal static double GetTileX(double longitude, int zoom)
        {
            // n = 2 ^ zoom
            // xtile = ((lon_deg + 180) / 360) * n
            return ((longitude + 180.0) / 360.0) * Math.Pow(2, zoom);
        }

        /// <summary>Returns the tile index along the Y axis for the specified latitude.</summary>
        /// <param name="latitude">The latitude coordinate.</param>
        /// <param name="zoom">The zoom level of the desired tile index.</param>
        /// <returns>The tile index along the Y axis.</returns>
        /// <remarks>The latitude is not checked to be valid and, therefore, the output may not be a valid index.</remarks>
        internal static double GetTileY(double latitude, int zoom)
        {
            // n = 2 ^ zoom
            // ytile = (1 - (log(tan(lat_rad) + sec(lat_rad)) / π)) / 2 * n
            double radians = latitude * Math.PI / 180.0;
            double log = Math.Log(Math.Tan(radians) + (1.0 / Math.Cos(radians)));
            return (1.0 - (log / Math.PI)) * Math.Pow(2, zoom - 1);
        }

    }
}
