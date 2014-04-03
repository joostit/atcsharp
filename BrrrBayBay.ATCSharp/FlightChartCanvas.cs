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
                    
                    g.FillEllipse(red, x - 6, y - 6, 12, 12);
                    g.FillEllipse(blk, x - 3, y - 3, 6, 6);
                }
            }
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

                        if(aircraftX <= rightX && aircraftX >= leftX &&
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
