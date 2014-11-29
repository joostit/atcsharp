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
using System.Drawing.Drawing2D;
using BrrrBayBay.Geography;

namespace BrrrBayBay.OsmLibrary
{
    public partial class MapCanvas : UserControl,  INotifyPropertyChanged
    {
        private Color mapBackColor = Color.DarkGray;
        private const int zoomDebounceTime = 150;
        private int bufferOverSizeTiles = 2;

        protected object screenBufferLock = new object();
        protected Bitmap screenBuffer;
        private DateTime lastZoomEvent = DateTime.Now;
        protected bool mouseIsDragging { get; private set; }
        private Point lastMousePoint;
        private Point pendingMouseMovePoint = new Point(0, 0);
        private TileManager tileManager;
        private MapSettings Settings;
        private volatile Boolean isRedrawing = false;
        public bool DrawScaleBar { get; set; }
        protected bool MouseMapDraggingEnabled { get; set; }
        private bool mapAvailable = false;
        private bool mouseHasBeenDragged = false;

        public event EventHandler<MapCursorChangedEventArgs> CursorPositionChanged;

        public bool MapEnabled { get; set; }

        protected TileManager Tiles
        {
            get
            {
                return tileManager;
            }
        }

        private double longtitude = 5.565330;
        [DesignerSerializationVisibilityAttribute(visibility: DesignerSerializationVisibility.Hidden)]
        public double Longtitude
        {
            get { return Math.Round(longtitude, 6); }
            set
            {
                if (Math.Round(value, 6) != longtitude)
                {
                    longtitude = Math.Round(value, 6);
                    raisePropertyChanged("Longtitude");
                }
            }
        }
        
        private double latitude = 52.167423;

        [DesignerSerializationVisibilityAttribute(visibility: DesignerSerializationVisibility.Hidden)]
        public double Latitude
        {
            get { return latitude; }
            set
            {
                if (Math.Round(value, 6) != Math.Round(latitude, 6))
                {
                    latitude = Math.Round(value, 6);
                    raisePropertyChanged("Latitude");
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

            MapEnabled = true;
            MouseMapDraggingEnabled = true;
            DrawScaleBar = true;

            screenBuffer = new Bitmap(1, 1);
            initScreenBuffer(false);
        }

        public void setSettings(MapSettings settings)
        {
            isRedrawing = true;
            this.Invalidate();
            this.Settings = settings;
            Latitude = settings.InitialLatitude;
            Longtitude = settings.InitialLongtitude;
            ZoomLevel = settings.InitialZoomLevel;

            ThreadPool.QueueUserWorkItem(delegate(object na)
            {
                try
                {
                    tileManager = new TileManager(settings);
                    tileManager.initialize();
                    mapAvailable = true;
                }
                catch
                {
                    mapAvailable = false;
                }

                initScreenBuffer(true, alsoRedrawTiles: false);
                triggerAsyncRedraw();
            });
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
                        screenBuffer = new Bitmap(this.Size.Width, this.Size.Height, PixelFormat.Format32bppPArgb);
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
            if (Settings != null)
            {
                initScreenBuffer(false, alsoRedrawTiles: false);
                this.Invalidate();
                triggerAsyncRedraw();
            }

            base.OnResize(e);
        }


        protected void performZoom(int steps)
        {
            this.ZoomLevel += steps;
            drawFastZoomLevelChange(steps);
            triggerAsyncRedraw();
        }


        private void drawFastZoomLevelChange(int direction)
        {
            RectangleF drawRect = default(RectangleF);
            isRedrawing = true;

            if (direction < 0)  // Shrink
            {
                drawRect = new RectangleF(screenBuffer.Size.Width / 4f, screenBuffer.Size.Height / 4f, screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
            }
            else    // Grow
            {
                drawRect = new RectangleF(0 - (screenBuffer.Size.Width / 2f), 0 - (screenBuffer.Size.Height / 2f), screenBuffer.Size.Width * 2, screenBuffer.Size.Height * 2);
            }

            lock (screenBufferLock)
            {
                Bitmap newBmp = new Bitmap(screenBuffer);
                Graphics g = Graphics.FromImage(screenBuffer);
                g.Clear(BackColor);
                setFastScaling(g);
                g.DrawImage(newBmp, drawRect);
                this.Refresh(); // Use refresh to force an immediate refresh
            }
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Settings != null)
            {
                if (MouseMapDraggingEnabled)
                {
                    if (e.Button == System.Windows.Forms.MouseButtons.Left)
                    {
                        pendingMouseMovePoint = new Point(0, 0);
                        lastMousePoint = e.Location;
                        mouseIsDragging = true;
                        mouseHasBeenDragged = false;
                    }
                }
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (MouseMapDraggingEnabled)
            {
                if (mouseIsDragging)
                {
                    if (mouseHasBeenDragged)
                    {
                        applyMouseMove();
                    }
                    mouseIsDragging = false;
                }
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (MouseMapDraggingEnabled)
            {
                if (mouseIsDragging)
                {
                    pendingMouseMovePoint.X += e.Location.X - lastMousePoint.X;
                    pendingMouseMovePoint.Y += e.Location.Y - lastMousePoint.Y;

                    lastMousePoint = e.Location;
                    mouseHasBeenDragged = true;
                    this.Invalidate();
                }
            }

            if (!mouseIsDragging)
            {
                calculateMousePosition(e.X, e.Y);
            }
            else
            {
                raiseCursorChangedEvent();
            }

            base.OnMouseMove(e);
        }

        private void calculateMousePosition(int x, int y)
        {
            LatLon coord = getLonLatFromScreenPixel(x, y);
            raiseCursorChangedEvent(coord.Longtitude, coord.Latitude);
        }

        private void applyMouseMove()
        {
            if (Settings != null)
            {
                isRedrawing = true;
                this.Refresh();

                PointF tileDist = new PointF();
                tileDist.X = (float)pendingMouseMovePoint.X / (float)tileManager.Utils.TileSize;
                tileDist.Y = (float)pendingMouseMovePoint.Y / (float)tileManager.Utils.TileSize;

                double centerTileX = tileManager.Utils.GetTileX(Longtitude, zoomLevel);
                double centerTileY = tileManager.Utils.GetTileY(Latitude, zoomLevel);

                centerTileX -= tileDist.X;
                centerTileY -= tileDist.Y;

                Longtitude = tileManager.Utils.GetLongitude(centerTileX, zoomLevel);
                Latitude = tileManager.Utils.GetLatitude(centerTileY, zoomLevel);

                triggerAsyncRedraw();
            }
        }


        protected override void OnMouseLeave(EventArgs e)
        {
            mouseIsDragging = false;
            raiseCursorChangedEvent();
        }

        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);
        }

        protected void triggerAsyncRedraw()
        {
            isRedrawing = true;
            ThreadPool.QueueUserWorkItem(redrawTiles, true);
        }

        private void setFastBlitting(Graphics g)
        {
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.None;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
        }


        private void setFastSprites(Graphics g)
        {
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        }

        private void setFastScaling(Graphics g)
        {
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighSpeed;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighSpeed;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.High;
        }

        private void redrawTiles(object boolAutoInvalidate)
        {
            if (this.DesignMode) return;

            lock (screenBufferLock)
            {
                Graphics g = Graphics.FromImage(screenBuffer);
                setFastBlitting(g);
                g.Clear(mapBackColor);

                if (MapEnabled && mapAvailable)
                {
                    Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);

                    int leftIndex = getLeftBorderTileIndex();
                    int topIndex = getTopBorderTileIndex();
                    int rightIndex = getRightBorderTileIndex();
                    int bottomIndex = getBottomBorderTileIndex();

                    for (int xIndex = leftIndex; xIndex <= rightIndex; xIndex++)
                    {
                        for (int yIndex = topIndex; yIndex <= bottomIndex; yIndex++)
                        {
                            Image tile = tileManager.getTile(zoomLevel, xIndex, yIndex);
                            if (tile != null)
                            {
                                g.DrawImageUnscaled(tile, getTileXBufferPixelCoordinate(xIndex), getTileYBufferPixelCoordinate(yIndex));
                            }
                        }
                    }

                    // crosshair
                    int crossOuterWidth = 15;
                    int crossInnerWidth = 5;
                    Pen thinBlack = new Pen(Color.Black);
                    g.DrawLine(thinBlack, center.X, center.Y - crossOuterWidth, center.X, center.Y - crossInnerWidth);
                    g.DrawLine(thinBlack, center.X, center.Y + crossOuterWidth, center.X, center.Y + crossInnerWidth);

                    g.DrawLine(thinBlack, center.X - crossOuterWidth, center.Y, center.X - crossInnerWidth, center.Y);
                    g.DrawLine(thinBlack, center.X + crossOuterWidth, center.Y, center.X + crossInnerWidth, center.Y);
                }

                isRedrawing = false;
                pendingMouseMovePoint = new Point(0, 0);
            }

            if ((bool)boolAutoInvalidate)
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate()
                    {
                        this.Invalidate();
                    }));
                }
                else
                {
                    this.Invalidate();
                }
            }
        }

        protected int getScreenXPixelFromLongtitude(double longtitude)
        {
            double tileXCoordinate = tileManager.Utils.GetTileX(longtitude, zoomLevel);
            double centerTileX = getCenterTileX();
            double val = ((tileXCoordinate - centerTileX) * tileManager.Utils.TileSize) + (this.Width / 2.0);
            return (int)Math.Round(val);
        }

        protected int getScreenYPixelFromLatitude(double latitude)
        {
            double tileYCoordinate = tileManager.Utils.GetTileY(latitude, zoomLevel);
            double centerTileY = getCenterTileY();
            double val = ((tileYCoordinate - centerTileY) * tileManager.Utils.TileSize) + (this.Height / 2.0);
            return (int)Math.Round(val);
        }


        protected Point getScreenCoordinateFromLatLon(LatLon point)
        {
            Point pt = new Point();
            pt.X = getScreenXPixelFromLongtitude(point.Longtitude);
            pt.Y = getScreenYPixelFromLatitude(point.Latitude);
            return pt;
        }

        protected LatLon getLonLatFromScreenPixel(int xPx, int yPx)
        {
            double centerTileX = getCenterTileX();
            double centerX = this.Width / 2;
            double pointerXTileIndex = xPx - centerX;
            double xTileIndex = centerTileX + (pointerXTileIndex / tileManager.Utils.TileSize);

            double centerTileY = getCenterTileY();
            double centerY = this.Height / 2;
            double pointerYTileIndex = yPx - centerY;
            double yTileIndex = centerTileY + (pointerYTileIndex / tileManager.Utils.TileSize);

            LatLon coord = TileToWorldPos(xTileIndex, yTileIndex, zoomLevel);
            return coord;
        }


        public LatLon TileToWorldPos(double tile_x, double tile_y, int zoom)
        {
            LatLon p = new LatLon();
            double n = Math.PI - ((2.0 * Math.PI * tile_y) / Math.Pow(2.0, zoom));

            p.Longtitude = (float)((tile_x / Math.Pow(2.0, zoom) * 360.0) - 180.0);
            p.Latitude = (float)(180.0 / Math.PI * Math.Atan(Math.Sinh(n)));

            return p;
        }

        protected int getBufferXPixelFromLongtitude(double longtitude)
        {
            double tileXCoordinate = tileManager.Utils.GetTileX(longtitude, zoomLevel);
            double centerTileX = getCenterTileX();
            double val = ((tileXCoordinate - centerTileX) * tileManager.Utils.TileSize) + (screenBuffer.Width / 2.0);
            return (int)Math.Round(val);
        }

        protected int getBufferYPixelFromLatitude(double latitude)
        {
            double tileYCoordinate = tileManager.Utils.GetTileY(latitude, zoomLevel);
            double centerTileY = getCenterTileY();
            double val = ((tileYCoordinate - centerTileY) * tileManager.Utils.TileSize) + (screenBuffer.Height / 2.0);
            return (int)Math.Round(val);
        }


        private int getTileXBufferPixelCoordinate(double tileXCoordinate)
        {
            Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
            double centerTileX = getCenterTileX();
            double val = ((tileXCoordinate - centerTileX) * tileManager.Utils.TileSize) + center.X;
            return (int)Math.Round(val);
        }


        private int getTileYBufferPixelCoordinate(double tileYCoordinate)
        {
            Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
            double centerTileY = getCenterTileY();
            double val = ((tileYCoordinate - centerTileY) * tileManager.Utils.TileSize) + center.Y;
            return (int)Math.Round(val);
        }


        protected double getCenterTileX()
        {
           return tileManager.Utils.GetTileX(Longtitude, zoomLevel);
        }

        protected double getCenterTileY()
        {
            return tileManager.Utils.GetTileY(Latitude, zoomLevel);
        }

        protected int getLeftBorderTileIndex()
        {
            Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
            int centerTileXIndex = (int)Math.Floor(getCenterTileX());
            return centerTileXIndex - (int)Math.Ceiling((double)center.X / (double)tileManager.Utils.TileSize) - bufferOverSizeTiles;
        }

        protected int getTopBorderTileIndex()
        {
            Point center = new Point(screenBuffer.Size.Width / 2, screenBuffer.Size.Height / 2);
            int centerTileYIndex = (int)Math.Floor(getCenterTileY());
            return centerTileYIndex - (int)Math.Ceiling((double)center.Y / (double)tileManager.Utils.TileSize) - bufferOverSizeTiles;
        }

        protected int getRightBorderTileIndex()
        {
            int leftIndex = getLeftBorderTileIndex();
            return leftIndex + (int)Math.Ceiling((double)screenBuffer.Width / (double)tileManager.Utils.TileSize) + 1 + bufferOverSizeTiles;
        }

        protected int getBottomBorderTileIndex()
        {
            int topIndex = getTopBorderTileIndex();
            return topIndex + (int)Math.Ceiling((double)screenBuffer.Height / (double)tileManager.Utils.TileSize) + 1 + bufferOverSizeTiles;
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
                //setFastBlitting(g);
                if (tileManager != null && screenBuffer != null)
                {
                    g.DrawImageUnscaled(screenBuffer, pendingMouseMovePoint.X - (bufferOverSizeTiles * tileManager.Utils.TileSize), pendingMouseMovePoint.Y - (bufferOverSizeTiles * tileManager.Utils.TileSize));
                }
                else
                {
                    g.Clear(mapBackColor);
                }
            }

            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            if (mouseIsDragging)
            {
                Pen centerLinePen = new Pen(Color.FromArgb(128, Color.Black));
                g.DrawLine(centerLinePen, this.Width / 2, 0, this.Width / 2, this.Height);
                g.DrawLine(centerLinePen, 0, this.Height / 2, this.Width, this.Height / 2);
            }

            if (isRedrawing)
            {
                string loadingString = "   Loading...   ";
                Brush stringBrush = Brushes.White;
                Pen WhitePen = new Pen(Color.White, 2);
                SizeF stringSize = g.MeasureString(loadingString, SystemFonts.DefaultFont);
                g.FillRectangle(Brushes.Black, this.Width - stringSize.Width - 8, this.Height - stringSize.Height - 8, stringSize.Width + 4, stringSize.Height + 4);
                g.DrawRectangle(WhitePen, this.Width - stringSize.Width - 8, this.Height - stringSize.Height - 8, stringSize.Width + 4, stringSize.Height + 4);
                g.DrawString(loadingString, SystemFonts.DefaultFont, stringBrush, this.Width - stringSize.Width - 6, this.Height - stringSize.Height - 6);
            }
            else
            {
                if (Settings != null)
                {
                    if (DrawScaleBar)
                    {
                        drawScaleBar(g);
                    }
                }
            }
        }

        private void drawScaleBar(Graphics g)
        {
            int barHeight = 5;

            Pen blackPen = new Pen(Color.Black);
            Brush whiteBrush = Brushes.White;
            Brush blackBrush = Brushes.Black;

            int rightPos = (int)(this.Width - 30);
            int leftPos = (int)(this.Width * 0.75);
            int barYPos = (int)(this.Height - 40);
            int regionPxLength = rightPos - leftPos;

            int regionLengthM =(int) getMetersFromPixels( regionPxLength);
            int scaleBarUnit = getSuitableUnitLength((int)Math.Round(regionLengthM / 3.0));
            double singleBarPixels = getPixelsFromMeters(scaleBarUnit);

            g.FillRectangle(whiteBrush, (float)(rightPos - 2 * singleBarPixels), barYPos, (float)singleBarPixels, barHeight);
            g.FillRectangle(blackBrush, (float)(rightPos - 3 * singleBarPixels), barYPos, (float)singleBarPixels, barHeight);
            g.FillRectangle(blackBrush, (float)(rightPos - singleBarPixels), barYPos, (float)singleBarPixels, barHeight);
            g.DrawRectangle(blackPen, (float)(rightPos - 3 * singleBarPixels), barYPos, (float)(3 * singleBarPixels), barHeight);
            
            string scaleTxt = getLengthString(scaleBarUnit);

            // Create a gradient path brush and draw the scale bar text
            SizeF txtSize = g.MeasureString(scaleTxt, SystemFonts.DefaultFont);
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse((float)(rightPos - 3 * singleBarPixels) - 2, (barYPos + barHeight + 5) - 2, txtSize.Width + 4, txtSize.Height + 4);
            PathGradientBrush pgb = new PathGradientBrush(gp);
            pgb.CenterColor = Color.White;
            pgb.SurroundColors = new Color[] { Color.FromArgb(64, Color.White) };
            g.FillEllipse(pgb, (float)(rightPos - 3 * singleBarPixels) - 2, (barYPos + barHeight + 5) - 2, txtSize.Width + 4, txtSize.Height + 4);
            g.DrawString(scaleTxt, SystemFonts.DefaultFont, blackBrush, new PointF((float)(rightPos - 3 * singleBarPixels), barYPos + barHeight + 5));
        }


        protected double getMetersFromPixels(double pixels)
        {
            double resolution = 156543.034 * Math.Cos(Latitude * (Math.PI / 180)) / Math.Pow(2, ZoomLevel);
            return resolution * pixels;
        }

        protected double getPixelsFromMeters(double meters)
        {
            double resolution = 156543.034 * Math.Cos(Latitude * (Math.PI / 180)) / Math.Pow(2, ZoomLevel);
            return meters / resolution;
        }

        protected string getLengthString(int lengthM)
        {
            double km = lengthM / 1000.0;
            if (km >= 1) return km.ToString() + " km";
            else return lengthM + " m";
        }

        /// <summary>
        /// Determines a suitable scale for the selected distance in meters
        /// </summary>
        /// <param name="regionM"></param>
        /// <returns></returns>
        protected int getSuitableUnitLength(double regionM)
        {
            if (regionM > 10000000) return 10000000;    // 10000 km
            if (regionM > 5000000) return 5000000;      // 5000 km
            if (regionM > 1000000) return 1000000;      // 1000 km
            if (regionM > 500000) return 500000;        // 500 km
            if (regionM > 100000) return 100000;        // 100 km
            if (regionM > 50000) return 50000;          // 50 km
            if (regionM > 10000) return 10000;          // 10 km
            if (regionM > 5000) return 5000;            // 5 km
            if (regionM > 1000) return 1000;            // 1 km
            if (regionM > 500) return 500;              // 0.5 km
            if (regionM > 100) return 100;              // 0.1 km
            return 50;                // 0.05 km
        }



        public event PropertyChangedEventHandler PropertyChanged;

        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        protected void raiseCursorChangedEvent(double? lon = null, double? lat = null)
        {
            if (CursorPositionChanged != null)
            {
                if (lon != null && lat != null)
                {
                    CursorPositionChanged.Invoke(this, new MapCursorChangedEventArgs(lon.Value, lat.Value));
                }
                else
                {
                    CursorPositionChanged.Invoke(this, new MapCursorChangedEventArgs());
                }
            }
        }

    }
}
