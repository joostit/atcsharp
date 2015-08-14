using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BrrrBayBay.ATCSharpMain.Controls.Layers
{
    class FlightPlotLayer : PlotLayerBase
    {

        AircraftInfoPlot aip = new AircraftInfoPlot();

        public FlightPlotLayer()
        {
            Loaded += AircraftPlotControl_Loaded;
        }

        private void AircraftPlotControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            
            MapCanvas.ZoomChanged += MapCanvas_viewChanged;
            MapCanvas.PanChanged += MapCanvas_viewChanged;

            

           
            this.Children.Add(aip);

        }

        

        private void MapCanvas_viewChanged(object sender, EventArgs e)
        {
            Point xy = MapCanvas.GetScreenCoordinatesFromLatLon(new LatLon(6.771556, 52.287414));

            Canvas.SetLeft(aip, xy.X);
            Canvas.SetTop(aip, xy.Y);
        }


    }
}
