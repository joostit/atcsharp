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
using System.Threading;

namespace BrrrBayBay.OsmLibrary
{
    public partial class MapCanvas : UserControl,  INotifyPropertyChanged
    {
        private Color mapBackColor = Color.DarkGray;
        private const int zoomDebounceTime = 150;
        private int bufferOverSizeTiles = 2;

        private object screenBufferLock = new object();
        private Bitmap screenBuffer;
        private DateTime lastZoomEvent = DateTime.Now;
        private bool leftMouseDown;
        private Point lastMousePoint;
        private Point pendingMouseMovePoint = new Point(0, 0);
        private TileManager tileManager;
        private MapSettings Settings;
        private bool invalidateRequired = false;

        
        public Boolean InvalidateRequired
        {
            get
            {
                return invalidateRequired;
            }
            private set
            {
                if (invalidateRequired != value)
                {
                    value = invalidateRequired;
                    raisePropertyChanged("InvalidateRequired");
                }
            }
        }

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
                    InvalidateRequired = true;
                    raisePropertyChanged("Longtitude");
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
                    InvalidateRequired = true;
                    raisePropertyChanged("Lattitude");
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
                    if (tileManager.isValidZoom(value))
                    {
                        zoomLevel = value;
                        InvalidateRequired = true;
                        raisePropertyChanged("ZoomLevel");
                    }
                }
            }
        }


        public MapCanvas()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            screenBuffer = new Bitmap(1, 1);
            initScreenBuffer(false);
        }

        public void setSettings(MapSettings settings)
        {
            this.Settings = settings;
            Lattitude = settings.initialLattitude;
            Longtitude = settings.initialLongtitude;

            ThreadPool.QueueUserWorkItem(delegate(object na)
            {
                tileManager = new TileManager(settings);
                tileManager.initialize();

                initScreenBuffer(true, alsoRedrawTiles: false);
                triggerAsyncRedraw();
            });
        }

        public void RedrawMap()
        {
            if(Settings !=null) triggerAsyncRedraw();
        }


        private void initScreenBuffer(bool forceReInit, bool alsoRedrawTiles = true)
        {
            lock (screenBufferLock)
            {
                if ((screenBuffer.Size != this.Size) || forceReInit)
                {
                    if (Settings != null)
                    {
                        screenBuffer = new Bitmap(this.Size.Width + (2 * bufferOverSizeTiles * tileManager.Utils.TileSize), this.Size.Height + (2 * bufferOverSizeTiles * tileManager.Utils.TileSize), PixelFormat.Format32bppArgb);
                    }
                    else
                    {
                        screenBuffer = new Bitmap(this.Size.Width, this.Size.Height, PixelFormat.Format32bppArgb);
                    }
                }

                Graphics g = Graphics.FromImage(screenBuffer);
                g.Clear(mapBackColor);
                g.Dispose();

                if (alsoRedrawTiles)
                {
                    if (Settings != null)
                    {
                        redrawTiles(true);
                    }
                    else
                    {
                        this.Invalidate();
                    }
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            initScreenBuffer(false);
            base.OnResize(e);
            this.Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (Settings != null)
            {
                if ((DateTime.Now - lastZoomEvent).TotalMilliseconds > zoomDebounceTime)
                {
                    int ticks = Math.Sign(e.Delta);

                    this.ZoomLevel += ticks;
                    lastZoomEvent = DateTime.Now;
                    triggerAsyncRedraw();
                }
            }
            base.OnMouseWheel(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Settings != null)
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    pendingMouseMovePoint = new Point(0, 0);
                    lastMousePoint = e.Location;
                    leftMouseDown = true;
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (leftMouseDown)
            {
                leftMouseDown = false;
                applyMouseMove();
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (leftMouseDown)
            {
                pendingMouseMovePoint.X += e.Location.X - lastMousePoint.X;
                pendingMouseMovePoint.Y += e.Location.Y - lastMousePoint.Y;

                lastMousePoint = e.Location;
                this.Invalidate();
            }

            base.OnMouseMove(e);
        }


        private void applyMouseMove()
        {
            if (Settings != null)
            {
                PointF tileDist = new PointF();
                tileDist.X = (float)pendingMouseMovePoint.X / (float)tileManager.Utils.TileSize;
                tileDist.Y = (float)pendingMouseMovePoint.Y / (float)tileManager.Utils.TileSize;

                double centerTileX = tileManager.Utils.GetTileX(Longtitude, zoomLevel);
                double centerTileY = tileManager.Utils.GetTileY(Lattitude, zoomLevel);

                centerTileX -= tileDist.X;
                centerTileY -= tileDist.Y;

                Longtitude = tileManager.Utils.GetLongitude(centerTileX, zoomLevel);
                Lattitude = tileManager.Utils.GetLatitude(centerTileY, zoomLevel);

                pendingMouseMovePoint = new Point(0, 0);
                triggerAsyncRedraw();
            }
        }


        protected override void OnMouseLeave(EventArgs e)
        {
            leftMouseDown = false;
        }

        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);
        }

        private void triggerAsyncRedraw()
        {
            ThreadPool.QueueUserWorkItem(redrawTiles, true);
        }

        private void redrawTiles(object boolAutoInvalidate)
        {
            if (this.DesignMode) return;

            lock (screenBufferLock)
            {
                Graphics g = Graphics.FromImage(screenBuffer);
                g.Clear(mapBackColor);

                Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
                double centerTileX = tileManager.Utils.GetTileX(Longtitude, zoomLevel);
                double centerTileY = tileManager.Utils.GetTileY(Lattitude, zoomLevel);

                int centerTileXIndex = (int)Math.Floor(centerTileX);
                int centerTileYIndex = (int)Math.Floor(centerTileY);

                int pixelXOffset = (int)((centerTileX - (double)centerTileXIndex) * (double)tileManager.Utils.TileSize);
                int pixelYOffset = (int)((centerTileY - (double)centerTileYIndex) * (double)tileManager.Utils.TileSize);

                int leftIndex = centerTileXIndex - (int)Math.Ceiling((double)center.X / (double)tileManager.Utils.TileSize) - bufferOverSizeTiles;
                int topIndex = centerTileYIndex - (int)Math.Ceiling((double)center.Y / (double)tileManager.Utils.TileSize) - bufferOverSizeTiles;
                int rightIndex = leftIndex + (int)Math.Ceiling((double)screenBuffer.Width / (double)tileManager.Utils.TileSize) + 1 + bufferOverSizeTiles;
                int bottomIndex = topIndex + (int)Math.Ceiling((double)screenBuffer.Height / (double)tileManager.Utils.TileSize) + 1 + bufferOverSizeTiles;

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
                            //g.DrawString(new TileDescriptor(zoomLevel, xIndex, yIndex).ToString(), SystemFonts.DefaultFont, Brushes.Black, new PointF(rowPos, colPos));
                        }
                        colPos += tileManager.Utils.TileSize;
                    }
                    rowPos += tileManager.Utils.TileSize;
                }

                // Draw the centerPoint
                //Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
                Brush blk = Brushes.Black;
                g.FillEllipse(blk, center.X - 5, center.Y - 5, 10, 10);

            }

            if ((bool)boolAutoInvalidate)
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate()
                    {
                        this.Invalidate();
                        InvalidateRequired = false;
                    }));
                }
                else
                {
                    this.Invalidate();
                }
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
                g.DrawImageUnscaled(screenBuffer, pendingMouseMovePoint.X - (bufferOverSizeTiles * tileManager.Utils.TileSize), pendingMouseMovePoint.Y - (bufferOverSizeTiles * tileManager.Utils.TileSize));
            }

            if (leftMouseDown)
            {
                Pen centerLinePen = new Pen(Color.FromArgb(128, Color.Black));
                g.DrawLine(centerLinePen, this.Width / 2, 0, this.Width / 2, this.Height);
                g.DrawLine(centerLinePen, 0, this.Height / 2, this.Width, this.Height / 2);
            }

            drawScaleBar(g);
        }

        private void drawScaleBar(Graphics g)
        {
            // resolution in meters per pixel
            double resolution = 156543.034 * Math.Cos(Lattitude * (Math.PI / 180)) / Math.Pow(2, ZoomLevel);
            double pxPerKm = (1.0 / resolution) * 1000;

            Pen blackPen = new Pen(Color.Black);
            Brush whiteBrush = Brushes.White;
            Brush blackBrush = Brushes.Black;

            int rightPos = (int)(this.Width * 0.9);
            int leftPos = (int)(this.Width * 0.7);
            int pxLength = rightPos - leftPos;

            double distM = resolution * pxLength; 

            // ToDo Draw scale bar
        }





        public event PropertyChangedEventHandler PropertyChanged;

        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
