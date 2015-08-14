using BrrrBayBay.ATCSharp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BrrrBayBay.ATCSharpMain.Controls
{
    class FlightPlotControl : PlotLayerBase
    {

        Label debugLabel = new Label();

        public FlightPlotControl()
        {
            Loaded += AircraftPlotControl_Loaded;
        }

        private void AircraftPlotControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {

            this.Children.Add(debugLabel);
            Canvas.SetTop(debugLabel, 50);
            
            MapCanvas.ZoomChanged += MapCanvas_viewChanged;
            MapCanvas.PanChanged += MapCanvas_viewChanged;

            AircraftPlotPoint app = new AircraftPlotPoint();

        }

        

        private void MapCanvas_viewChanged(object sender, EventArgs e)
        {
            Point xy = MapCanvas.GetScreenCoordinatesFromLatLon(new Geography.LatLon(6.771589, 52.287327));
            debugLabel.Content = xy.ToString();
        }


    }
}
