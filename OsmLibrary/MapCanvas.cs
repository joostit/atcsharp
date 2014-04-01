using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace OsmLibrary
{
    public partial class MapCanvas : UserControl
    {
        private Color mapBackColor = Color.Red;

        private object screenBufferLock = new object();
        private Bitmap screenBuffer;
        private double longtitude = 5.565330;

        [DesignerSerializationVisibilityAttribute(visibility: DesignerSerializationVisibility.Hidden)]
        public double Longtitude
        {
            get { return longtitude; }
            set
            {
                if (value != longtitude)
                {
                    longtitude = value;
                    redrawTiles();
                }
            }
        }
        
        private double lattitude = 52.167423;

        [DesignerSerializationVisibilityAttribute(visibility: DesignerSerializationVisibility.Hidden)]
        public double Lattitude
        {
            get { return lattitude; }
            set
            {
                if (value != lattitude)
                {
                    lattitude = value;
                    redrawTiles();
                }
            }
        }

        private int zoomLevel = 12;

        [DesignerSerializationVisibilityAttribute(visibility: DesignerSerializationVisibility.Hidden)]
        public int ZoomLevel
        {
            get { return zoomLevel; }
            set
            {
                if (value != zoomLevel)
                {
                    zoomLevel = value;
                    redrawTiles();
                }
            }
        }


        TileManager tileManager = new TileManager();

        public MapCanvas()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            screenBuffer = new Bitmap(1, 1);
            initScreenBuffer();
        }


        private void initScreenBuffer()
        {

            lock (screenBufferLock)
            {
                if (screenBuffer.Size != this.Size)
                {
                    screenBuffer = new Bitmap(this.Size.Width, this.Size.Height, PixelFormat.Format32bppArgb);
                }

                Graphics g = Graphics.FromImage(screenBuffer);
                g.Clear(Color.Red);
                g.Dispose();

                redrawTiles();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            initScreenBuffer();
            base.OnResize(e);
            this.Invalidate();
        }


        private void redrawTiles()
        {
            if (this.DesignMode) return;

            lock (screenBufferLock)
            {
                Graphics g = Graphics.FromImage(screenBuffer);
                g.Clear(Color.Red);

                Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
                double centerTileX = tileManager.Utils.GetTileX(longtitude, zoomLevel);
                double centerTileY = tileManager.Utils.GetTileY(lattitude, zoomLevel);

                int centerTileXIndex = (int)Math.Floor(centerTileX);
                int centerTileYIndex = (int)Math.Floor(centerTileY);

                int pixelXOffset = (int)((centerTileX - (double)centerTileXIndex) * (double)tileManager.Utils.TileSize);
                int pixelYOffset = (int)((centerTileY - (double)centerTileYIndex) * (double)tileManager.Utils.TileSize);

                int leftIndex = centerTileXIndex - (int) Math.Ceiling((double)center.X / (double)tileManager.Utils.TileSize);
                int topIndex = centerTileYIndex - (int)Math.Ceiling((double)center.Y / (double)tileManager.Utils.TileSize);
                int rightIndex = leftIndex + (int)Math.Ceiling((double)screenBuffer.Width / (double)tileManager.Utils.TileSize);
                int bottomIndex = topIndex + (int)Math.Ceiling((double)screenBuffer.Height / (double)tileManager.Utils.TileSize);

                int rowPos = (center.X - pixelXOffset) - ((centerTileXIndex - leftIndex) * tileManager.Utils.TileSize);
                for (int xIndex = leftIndex; xIndex <= rightIndex; xIndex++)
                {
                    int colPos = (center.Y - pixelYOffset) - ((centerTileYIndex - topIndex) * tileManager.Utils.TileSize);
                    for (int yIndex = topIndex; yIndex <= bottomIndex; yIndex++)
                    {
                        Image tile = tileManager.getTile(zoomLevel, xIndex, yIndex);
                        if (tile != null)
                        {
                            g.DrawImageUnscaled(tile, rowPos, colPos);
                        }
                        colPos += tileManager.Utils.TileSize;
                    }
                    rowPos += tileManager.Utils.TileSize;
                }

                // Draw the centerPoint
                Brush blk = Brushes.Black;
                g.FillEllipse(blk, center.X - 5, center.Y - 5, 10, 10);
            }
        }


        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // We paint the background ourselves
            //base.OnPaintBackground(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            
            lock (screenBufferLock)
            {
                g.DrawImageUnscaled(screenBuffer, 0, 0);
            }

        }

    }
}
