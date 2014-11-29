using BrrrBayBay.AircraftTracking;
using BrrrBayBay.AirspaceLib;
using BrrrBayBay.AirspaceLib.Types;
using BrrrBayBay.ATCSharp.Settings;
using BrrrBayBay.Geography;
using BrrrBayBay.OsmLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BrrrBayBay.ATCSharp
{
    public class FlightChartCanvas : MapCanvas
    {
        public event EventHandler<AircraftSelectedEventArgs> AircraftSelected;
        public event EventHandler<CourseEventArgs> NewCourse;

        private object aircraftListLock = new object();
        private const double RAD = Math.PI / 180.0;
        private Dictionary<string, AircraftSymbol> aircraftList = new Dictionary<string, AircraftSymbol>();
        private Color SymbolForeColor = Color.Black;
        private Color SymbolSelectedColor = Color.Red;
        private Color SymbolDimForeColor = Color.Black;
        private Color SymbolForeBackColor = Color.FromArgb(150, Color.White);
        private Font selectedSmallFont = new Font("Courier New", 8.5f, FontStyle.Bold);
        private Font smallFont = new Font("Courier New", 8f);
        private Font verySmallFont = new Font(SystemFonts.DefaultFont.FontFamily, 7);
        private Pen tracePen = new Pen(Color.Gray);
        private Pen selectedTracePen = new Pen(Color.Red, 2);
        private Pen courseLinePen = new Pen(Color.Yellow, 1.5f);

        private Pen AirspaceBorderPen = new Pen(Color.Orange, 0.5f);

        public RuntimeSettings RuntimeConfig { get; set; }
        private LatLon CourseStartPoint = null;
        private LatLon CourseEndPoint = null;

        private bool drawAllTraces = false;
        private AirspaceCollection airspaces;
        
        private ChartMouseModes mouseDragMode = ChartMouseModes.MoveMap;

        public ChartMouseModes MouseDragMode
        {
            get { return mouseDragMode; }
            set
            {
                mouseDragMode = value;
                base.MouseMapDraggingEnabled = mouseDragMode == ChartMouseModes.MoveMap;
            }
        }

        public Boolean DrawAllTraces
        {
            get
            {
                return drawAllTraces;
            }
            set
            {
                drawAllTraces = value;
                if (this.IsHandleCreated)
                {
                    this.Invalidate();
                }
            }
        }

        public FlightChartCanvas()
        {
            this.BackColor = Color.Black;
            drawAllTraces = true;

            createCourseLinePen();
        }

        private void createCourseLinePen()
        {
            // Create two AdjustableArrowCap objects
            AdjustableArrowCap cap1 = new AdjustableArrowCap(1, 1, false);
            AdjustableArrowCap cap2 = new AdjustableArrowCap(2, 1);

            // Set cap properties
            cap1.BaseCap = LineCap.Round;
            cap1.BaseInset = 5;
            cap1.StrokeJoin = LineJoin.Bevel;
            cap2.WidthScale = 3;
            cap2.BaseCap = LineCap.Square;
            cap2.Height = 1;

            // Set CustomStartCap and CustomEndCap properties
            courseLinePen.CustomStartCap = cap1;
            courseLinePen.CustomEndCap = cap2;
        }


        public void setSettings(MapSettings settings, AirspaceCollection airspaces)
        {
            this.airspaces = airspaces;
            base.setSettings(settings);
        }


        public void ApplyPlotSettings()
        {
            switch (RuntimeConfig.PlotSettings.PlotType)
            {
                case AircraftPlotTypes.Map:
                    applyMapPlotSettings();
                    break;
                case AircraftPlotTypes.Radar:
                    applyRadarPlotSettings();
                    break;
                default:
                    break;
            }

            this.Refresh();
        }

        public void ZoomIn()
        {
            performZoom(1);
        }

        public void ZoomOut()
        {
            performZoom(-1);
        }


        private void applyMapPlotSettings()
        {
            base.MapEnabled = true;
            base.MouseMapDraggingEnabled = true;
            mouseDragMode = ChartMouseModes.MoveMap;
            SymbolForeColor = Color.Black;
            SymbolForeBackColor = Color.FromArgb(150, Color.White);
            SymbolDimForeColor = ControlPaint.DarkDark(Color.DarkGray);

            base.triggerAsyncRedraw();
            this.Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            AircraftSymbol selected = null;
            int diff = 4;
            lock (aircraftListLock)
            {
                foreach (AircraftSymbol ac in aircraftList.Values)
                {
                    if ((ac.Aircraft.Longitude == null) || (ac.Aircraft.Latitude == null)) continue;
                    int x = getScreenXPixelFromLongtitude(ac.Aircraft.Longitude.Value);
                    int y = getScreenYPixelFromLatitude(ac.Aircraft.Latitude.Value);

                    if ((x > e.X - diff) && (x < e.X + diff) && (y > e.Y - diff) && (y < e.Y + diff))
                    {
                        selected = ac;
                        break;
                    }
                }
            }

            if (selected != null)
            {
                //selectSingleAircraft(selected.Aircraft.Icao24);
                raiseAircraftSelected(selected.Aircraft.Icao24);
            }
            else
            {
               // raiseAircraftSelected(null);
            }
            base.OnMouseClick(e);
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (mouseDragMode == ChartMouseModes.CoursePlot)
            {
                CourseStartPoint = getLonLatFromScreenPixel(e.X, e.Y);
                CourseEndPoint = null;
            }
            base.OnMouseDown(e);
        }


        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (CourseStartPoint != null)
            {
                raiseNewCourse();
                this.Invalidate();
            }

            CourseStartPoint = null;
            CourseEndPoint = null;

            base.OnMouseUp(e);
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (CourseStartPoint != null)
            {
                CourseEndPoint = getLonLatFromScreenPixel(e.X, e.Y);

                double distance = CoordinateConversion.GetDistanceBetweenCoordinates(CourseStartPoint, CourseEndPoint);
                double course = CoordinateConversion.GetBearing(CourseStartPoint, CourseEndPoint);

                raiseNewCourse(course, distance);
                this.Invalidate();
            }

            base.OnMouseMove(e);
        }



        private void raiseNewCourse(double? course = null, double? distance = null)
        {
            if (NewCourse != null)
            {
                CourseEventArgs args;
                if (course != null && distance != null)
                {
                    args = new CourseEventArgs(course.Value, distance.Value);
                }
                else
                {
                    args = new CourseEventArgs();
                }
                NewCourse.Invoke(this, args);
            }
        }

        private void raiseAircraftSelected(string icao24)
        {
            if (AircraftSelected != null)
            {
                AircraftSelected(this, new AircraftSelectedEventArgs(icao24));
            }
        }

        private void applyRadarPlotSettings()
        {
            base.MapEnabled = false;
            base.MouseMapDraggingEnabled = false;
            SymbolForeColor = Color.Lime;
            SymbolForeBackColor = Color.FromArgb(150, Color.Lime);
            SymbolDimForeColor = Color.FromArgb(150, Color.Lime);
        }


        public void removeAircraft(string icao24)
        {
            lock (aircraftListLock)
            {
                aircraftList.Remove(icao24);
            }
            this.Invalidate();
        }

        public void addAircraft(Aircraft aircraft)
        {
            lock (aircraftListLock)
            {
                aircraftList.Add(aircraft.Icao24, new AircraftSymbol(aircraft));
            }
            this.Invalidate();
        }

        public void deselectAllAircraft()
        {
            lock (aircraftListLock)
            {
                foreach (AircraftSymbol sb in aircraftList.Values)
                {
                    sb.IsSelected = false;
                }
            }
            this.Invalidate();
        }

        public void selectSingleAircraft(string icao24)
        {
            lock (aircraftListLock)
            {
                foreach (AircraftSymbol sb in aircraftList.Values)
                {
                    sb.IsSelected = (sb.Aircraft.Icao24 == icao24);
                }
            }
            this.Invalidate();
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            try
            {
                // For the visual studio designer
                if (RuntimeConfig == null)
                {
                    e.Graphics.Clear(Color.LightBlue);
                    e.Graphics.DrawString("Flight chart canvas designer mode", SystemFonts.DefaultFont, Brushes.Black, new PointF(20, 20));
                    return;
                }

                // Only if we're in Map mode, we let the mapCanvas do the plotting
                if (RuntimeConfig.PlotSettings.PlotType == AircraftPlotTypes.Map)
                {
                    base.OnPaint(e);
                }
                else
                {
                    g.Clear(BackColor);
                    drawCrosshairAndScale(g);
                }

                if (!mouseIsDragging)
                {
                    drawAirspaces(g);

                    List<AircraftSymbol> aircraftsToDraw = getAircraftsWithinView();
                    AircraftSymbol selectedAc = null;
                    
                    foreach (AircraftSymbol ac in aircraftsToDraw)
                    {
                        if (ac.IsSelected)
                        {
                            selectedAc = ac;
                        }
                        else
                        {
                            drawAircraft(g, ac);
                        }
                    }
                    // Always draw the selected aircraft last so that it will be drawn over all others
                    if (selectedAc != null)
                    {
                        drawAircraft(g, selectedAc);
                    }
                }

                if (CourseStartPoint != null && CourseEndPoint != null)
                {
                    DrawCourseLine(g, CourseStartPoint, CourseEndPoint);
                }
            }
            catch (Exception exc)
            {
                System.Diagnostics.Trace.WriteLine(exc);
            }
        }

        private void DrawCourseLine(Graphics g, LatLon start, LatLon end)
        {
            int startX = getScreenXPixelFromLongtitude(start.Longtitude);
            int startY = getScreenYPixelFromLatitude(start.Latitude);

            int endX = getScreenXPixelFromLongtitude(end.Longtitude);
            int endY = getScreenYPixelFromLatitude(end.Latitude);

            // Draw line
            g.DrawLine(courseLinePen, startX, startY, endX, endY);
        }


        private void drawAircraft(Graphics g, AircraftSymbol ac)
        {
            Brush foreSelectedBrush = new SolidBrush(SymbolSelectedColor);
            Pen foreSelectedPen = new Pen(SymbolSelectedColor, 1);
            Brush foreBackBrush = new SolidBrush(SymbolForeBackColor);
            Brush dimBrush = new SolidBrush(SymbolDimForeColor);
            Brush foreBrush = new SolidBrush(SymbolForeColor);
            Pen thinForePen = new Pen(SymbolForeColor, 1); // ac.IsSelected ? new Pen(foreSelectedPen.Color, 2) : new Pen(SymbolForeColor, 1);
            Pen thinDimPen = new Pen(SymbolDimForeColor);
            Pen thickForePen =ac.IsSelected ? new Pen(SymbolForeColor, 4) : new Pen(SymbolForeColor, 2);
            Pen foreBackPenPen = ac.IsSelected ? new Pen(SymbolForeBackColor, 5) : new Pen(SymbolForeBackColor, 3);
            double heading = 0;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            Font annotationFont = ac.IsSelected ? selectedSmallFont : smallFont;

            int x = getScreenXPixelFromLongtitude(ac.Aircraft.Longitude.Value);
            int y = getScreenYPixelFromLatitude(ac.Aircraft.Latitude.Value);

            drawAircraftTrace(g, ac);

            // Aircraft backgrond dot
            if (ac.IsSelected)
            {
                g.FillEllipse(foreBackBrush, x - 8, y - 8, 16, 16);
            }
            else
            {
                g.FillEllipse(foreBackBrush, x - 6, y - 6, 12, 12);
            }


            // Heading indicator line
            if (ac.Aircraft.Track != null)
            {
                heading = ac.Aircraft.Track.Value;
                g.DrawLine(foreBackPenPen, x, y, x + (int)(Math.Sin(heading * RAD) * 22.0), y - (int)(Math.Cos(heading * RAD) * 22.0));
                g.DrawLine(thickForePen, x, y, x + (int)(Math.Sin(heading * RAD) * 20.0), y - (int)(Math.Cos(heading * RAD) * 20.0));
                g.DrawLine(thinForePen, x, y, x + (int)(Math.Sin(heading * RAD) * 22.0), y - (int)(Math.Cos(heading * RAD) * 22.0));
            }

            if (ac.IsSelected)
            {
                g.FillEllipse(foreBrush, x - 5, y - 5, 10, 10);
                g.FillEllipse(foreSelectedBrush, x - 3, y - 3, 6, 6);
            }
            else
            {
                g.FillEllipse(foreBrush, x - 4, y - 4, 8, 8);
            }

            string id = ac.Aircraft.Icao24;
            string spd = "";
            string alt = "";
            string vRate = "";


            if (ac.Aircraft.Callsign != null) id = ac.Aircraft.Callsign;
            if (ac.Aircraft.GroundSpeed != null) spd = Math.Round(ac.Aircraft.GroundSpeed.Value).ToString();
            if (ac.Aircraft.VerticalRate != null)
            {
                if (ac.Aircraft.VerticalRate == 0)
                {
                    vRate = "";
                }
                else
                {
                    vRate = (ac.Aircraft.VerticalRate.Value > 0) ? "+" + ac.Aircraft.VerticalRate.Value.ToString() : ac.Aircraft.VerticalRate.Value.ToString();
                }
            }
            if (ac.Aircraft.BarometricAltitude != null) alt = Math.Round((double)ac.Aircraft.BarometricAltitude.Value).ToString() + " " + vRate;

            SizeF stringSize = g.MeasureString(id, annotationFont);

            g.DrawLine(thinDimPen, x, y, x + 5, y + 20);
            g.DrawString(id, annotationFont, foreBrush, new PointF(x + 5, y + 20));
            g.DrawString(spd, annotationFont, dimBrush, new PointF(x + 5, y + 20 + stringSize.Height));
            g.DrawString(alt, annotationFont, dimBrush, new PointF(x + 5, y + 20 + (stringSize.Height * 2)));

        }

        private void drawAircraftTrace(Graphics g, AircraftSymbol ac)
        {
            int? lastX = null;
            int? lastY = null;

            foreach (BrrrBayBay.AircraftTracking.Coordinate co in ac.Aircraft.ShortCoordinates)
            {
                int x = getScreenXPixelFromLongtitude(co.Longitude);
                int y = getScreenYPixelFromLatitude(co.Latitude);

                if ((lastX != null) && (lastY != null))
                {
                    if (isPointInBounds(x, y) && isPointInBounds(lastX.Value, lastY.Value))
                    {
                        if (ac.IsSelected)
                        {
                            g.DrawLine(selectedTracePen, x, y, lastX.Value, lastY.Value);
                        }
                        else
                        {
                            if (DrawAllTraces)
                            {
                                g.DrawLine(tracePen, x, y, lastX.Value, lastY.Value);
                            }
                        }
                    }
                }
                lastX = x;
                lastY = y;
            }
        }


        private void drawCrosshairAndScale(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            Point center = new Point((int)Math.Round(this.Width / 2.0), (int)Math.Round(this.Height / 2.0));
            Pen crosshairPen = new Pen(SymbolForeBackColor, 1);
            Brush txtBrush = new SolidBrush(SymbolForeBackColor);

            // Get the appropriate scale circle sizes
            int smallestDistance = this.Width < this.Height ? this.Width : this.Height;
            double preferredRegionPixels = (smallestDistance / 2.0) / 3.0;
            double preferredMeters = base.getMetersFromPixels(preferredRegionPixels);
            double realMeters = base.getSuitableUnitLength(preferredMeters);
            
            // Draw circles
            drawScaleCircle(g, crosshairPen, txtBrush, realMeters);
            drawScaleCircle(g, crosshairPen, txtBrush, realMeters * 2);
            drawScaleCircle(g, crosshairPen, txtBrush, realMeters * 4);
            drawScaleCircle(g, crosshairPen, txtBrush, realMeters * 8);
            drawScaleCircle(g, crosshairPen, txtBrush, realMeters * 16);

            // Draw crosshair
            g.DrawLine(crosshairPen, center.X, 0, center.X, this.Height);
            g.DrawLine(crosshairPen, 0, center.Y, this.Width, center.Y);
        }



        private void drawAirspaces(Graphics g)
        {
            AirspaceCollection toDraw = getAllAirspacesInView();
            LatLon ptTo;
            AirspaceBorderCircle circle;
            AirspaceBorderPointsArc arc;
            LatLon ptFrom;

            foreach (Airspace ap in toDraw)
            {
                for (int i = 0; i < ap.BorderSections.Count; i++)
                {
                    // First get two connecting points
                    ptFrom = null;
                    ptTo = null;

                    if ((i == 0) && (ap.BorderSections.Count > 1))
                    {
                        ptFrom = ap.BorderSections[ap.BorderSections.Count - 1].EndPoint;
                    }

                    if (i > 0)
                    {
                        ptFrom = ap.BorderSections[i - 1].EndPoint;
                    }

                    ptTo = ap.BorderSections[i].StartPoint;

                    if ((ptFrom != null) && (ptFrom != null))
                    {
                        drawAirspaceBorderPointLine(g, ptTo, ptFrom);
                    }

                    circle = ap.BorderSections[i] as AirspaceBorderCircle;
                    arc = ap.BorderSections[i] as AirspaceBorderPointsArc;

                    if (circle != null)
                    {
                        drawAirspaceBorderCircle(g, circle);
                    }

                    if (arc != null)
                    {
                        drawAirspaceBorderPointArc(g, arc);
                    }
                }
            }

        }

        private void drawAirspaceBorderPointArc(Graphics g, AirspaceBorderPointsArc arc)
        {
            double toPta = CoordinateConversion.GetBearing(arc.Center, arc.PointA);
            double toPtb = CoordinateConversion.GetBearing(arc.Center, arc.PointB);

            double distA = CoordinateConversion.GetDistanceBetweenCoordinates(arc.Center, arc.PointA);
            double distB = CoordinateConversion.GetDistanceBetweenCoordinates(arc.Center, arc.PointB);

            double radius = (distA + distB) / 2.0;  // Take the mean  radius in  case the distances are unequal

            // Define the bounding rectangle for the full cirlce
            Rectangle rect = new Rectangle();
            LatLon left = CoordinateConversion.GetDestination(arc.Center, 270, radius);
            rect.X = getScreenXPixelFromLongtitude(left.Longtitude);    // Left point

            LatLon upper = CoordinateConversion.GetDestination(arc.Center, 360, radius);
            rect.Y = getScreenYPixelFromLatitude(upper.Latitude);    // upper point

            LatLon right = CoordinateConversion.GetDestination(arc.Center, 90, radius);
            int rightX = getScreenXPixelFromLongtitude(right.Longtitude);
            rect.Width = rightX - rect.X;    // right

            LatLon bottom = CoordinateConversion.GetDestination(arc.Center, 180, radius);
            int lowerY = getScreenYPixelFromLatitude(bottom.Latitude);
            rect.Height =  lowerY - rect.Y;  // bottom point

            if ((rect.Width == 0 || rect.Height == 0))
            {
                return;
            }

            Point center = getScreenCoordinateFromLatLon(arc.Center);
            Point pA = getScreenCoordinateFromLatLon(CoordinateConversion.GetDestination(arc.Center, toPta, radius));
            Point pB = getScreenCoordinateFromLatLon(CoordinateConversion.GetDestination(arc.Center, toPtb, radius));
            double sweep = calcSweepAngle(toPta, toPtb, arc.ClockWise);
            g.DrawArc(AirspaceBorderPen, rect, (float)toPta - 90f, (float)sweep);
        }


        private float calcSweepAngle(double start, double end, bool clockwise)
        {
            float retVal;
            double degDist = end - start;
            if (degDist < 0)
            {
                degDist = 360 + degDist;
            }

            if (!clockwise)
            {
                degDist = -360 + degDist;
            }

            retVal = (float)degDist;

            return retVal;
        }

        private void drawAirspaceBorderCircle(Graphics g, AirspaceBorderCircle circle)
        {
            Rectangle rect = new Rectangle();
            
            LatLon left = CoordinateConversion.GetDestination(circle.Center, 270, circle.Radius);
            rect.X = getScreenXPixelFromLongtitude(left.Longtitude);    // Left point

            LatLon upper = CoordinateConversion.GetDestination(circle.Center, 360, circle.Radius);
            rect.Y = getScreenYPixelFromLatitude(upper.Latitude);    // upper point

            LatLon right = CoordinateConversion.GetDestination(circle.Center, 90, circle.Radius);
            int rightX = getScreenXPixelFromLongtitude(right.Longtitude);
            rect.Width = rightX - rect.X;    // right

            LatLon bottom = CoordinateConversion.GetDestination(circle.Center, 180, circle.Radius);
            int lowerY = getScreenYPixelFromLatitude(bottom.Latitude);
            rect.Height =  lowerY - rect.Y;  // bottom point

            if (!(rect.Width == 0 || rect.Height == 0))
            {
                g.DrawEllipse(AirspaceBorderPen, rect);
            }
        }

        private void drawAirspaceBorderPointLine(Graphics g, LatLon ptTo, LatLon ptFrom)
        {
            int x1 = getScreenXPixelFromLongtitude(ptFrom.Longtitude);
            int y1 = getScreenYPixelFromLatitude(ptFrom.Latitude);
            int x2 = getScreenXPixelFromLongtitude(ptTo.Longtitude);
            int y2 = getScreenYPixelFromLatitude(ptTo.Latitude);

            g.DrawLine(AirspaceBorderPen, x1, y1, x2, y2);
        }

        private AirspaceCollection getAllAirspacesInView()
        {
            LatLon upperLeft = getLonLatFromScreenPixel(0, 0);
            LatLon topRight = getLonLatFromScreenPixel(this.Size.Height, this.Size.Width);
            return airspaces.getAirspacesWithinViewPort(upperLeft.Longtitude, upperLeft.Latitude, topRight.Longtitude, topRight.Latitude);
        }


        private void drawScaleCircle(Graphics g, Pen linePen, Brush txtBrush, double meters)
        {
            Point center = new Point((int)Math.Round(this.Width / 2.0), (int)Math.Round(this.Height / 2.0));
            int pixels = (int)Math.Round(base.getPixelsFromMeters(meters));
            g.DrawEllipse(linePen, center.X - pixels, center.Y - pixels, pixels * 2, pixels * 2);
            g.DrawString(base.getLengthString((int)Math.Round(meters)), verySmallFont, txtBrush, center.X, center.Y - pixels);
        }

        private List<AircraftSymbol> getAircraftsWithinView()
        {
            if (Tiles == null) return new List<AircraftSymbol>();

            List<AircraftSymbol> list = new List<AircraftSymbol>();
            int leftX = getLeftBorderTileIndex();
            int rightX = getRightBorderTileIndex();
            int topY = getTopBorderTileIndex();
            int bottomY = getBottomBorderTileIndex();

            double aircraftX;
            double aircraftY;

            lock (aircraftListLock)
            {
                foreach (AircraftSymbol ac in aircraftList.Values)
                {
                    if (ac.Aircraft.Latitude != null && ac.Aircraft.Longitude != null)
                    {
                        aircraftX = Tiles.Utils.GetTileX(ac.Aircraft.Longitude.Value, ZoomLevel);
                        aircraftY = Tiles.Utils.GetTileY(ac.Aircraft.Latitude.Value, ZoomLevel);

                        if (aircraftX <= rightX && aircraftX >= leftX &&
                            aircraftY <= bottomY && aircraftY >= topY)
                        {
                            list.Add(ac);
                        }
                    }
                }
            }
            return list;
        }


        private bool isPointInBounds(int x, int y)
        {
            if ((x < 0) ||
                (y < 0) ||
                (x > this.Width) ||
                (y > this.Height))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void updateAircraft()
        {
            if (!mouseIsDragging)
            {
                this.Invalidate();
            }
        }
    }
}
