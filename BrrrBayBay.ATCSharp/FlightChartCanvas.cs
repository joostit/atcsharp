using BrrrBayBay.AircraftTracking;
using BrrrBayBay.OsmLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.ATCSharp
{
    public class FlightChartCanvas : MapCanvas
    {
        private object aircraftListLock = new object();

        private const double RAD = Math.PI / 180.0;

        private Dictionary<string, AircraftSymbol> aircraftList = new Dictionary<string, AircraftSymbol>();

        public void removeAircraft(string icao24)
        {
            lock (aircraftListLock)
            {
                aircraftList.Remove(icao24);
            }
        }

        public void addAircraft(Aircraft aircraft)
        {
            lock (aircraftListLock)
            {
                aircraftList.Add(aircraft.Icao24, new AircraftSymbol(aircraft));
            }
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (!mouseDragging)
            {
                List<AircraftSymbol> aircraftsToDraw = getAircraftsWithinView();
                Brush red = Brushes.Red;
                Brush blk = Brushes.Black;

                foreach (AircraftSymbol ac in aircraftsToDraw)
                {
                    int x = getScreenXPixelFromLongtitude(ac.Aircraft.Longitude.Value);
                    int y = getScreenYPixelFromLattitude(ac.Aircraft.Latitude.Value);
                    
                    //g.FillEllipse(red, x - 6, y - 6, 12, 12);
                    //g.FillEllipse(blk, x - 3, y - 3, 6, 6);
                    drawAircraft(g, ac);
                }
            }
        }



        private void drawAircraft(Graphics g, AircraftSymbol ac)
        {
            Brush white = new SolidBrush(Color.FromArgb(150, Color.White));
            Brush blk = Brushes.Black;
            Pen thinBlackPen = new Pen(Color.Black, 1);
            Pen thickBlackPen = new Pen(Color.Black, 2);
            Pen WhithePen = new Pen(Color.FromArgb(180, Color.White), 5);
            double heading = 0;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            int x = getScreenXPixelFromLongtitude(ac.Aircraft.Longitude.Value);
            int y = getScreenYPixelFromLattitude(ac.Aircraft.Latitude.Value);

            // Aircraft backgrond dot
            g.FillEllipse(white, x - 7, y - 7, 14, 14);

            // Heading indicator line
            if (ac.Aircraft.Track != null)
            {
                heading = ac.Aircraft.Track.Value;
                g.DrawLine(WhithePen, x, y, x + (int)(Math.Sin(heading * RAD) * 22.0), y - (int)(Math.Cos(heading * RAD) * 22.0));
                g.DrawLine(thickBlackPen, x, y, x + (int)(Math.Sin(heading * RAD) * 20.0), y - (int)(Math.Cos(heading * RAD) * 20.0));
                g.DrawLine(thinBlackPen, x, y, x + (int)(Math.Sin(heading * RAD) * 22.0), y - (int)(Math.Cos(heading * RAD) * 22.0));
            }

            
            g.FillEllipse(blk, x - 5, y - 5, 10, 10);

            string id = ac.Aircraft.Icao24;
            if (ac.Aircraft.Callsign != null)
            {
                id = ac.Aircraft.Callsign;
            }
            g.DrawString(id, SystemFonts.DefaultFont, blk, new PointF(x, y + 20));
        }

        private List<AircraftSymbol> getAircraftsWithinView()
        {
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



        public void updateAircraft()
        {
            if (!mouseDragging)
            {
                this.Invalidate();
            }
        }
    }
}
