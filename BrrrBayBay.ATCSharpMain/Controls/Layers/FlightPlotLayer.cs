using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections;

namespace BrrrBayBay.ATCSharpMain.Controls.Layers
{
    class FlightPlotLayer : PlotLayerBase
    {

        public ObservableCollection<AircraftModel> TrackedAircraft
        {
            get { return (ObservableCollection<AircraftModel>)GetValue(TrackedAircraftProperty); }
            set { SetValue(TrackedAircraftProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TrackedAircraft.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TrackedAircraftProperty =
            DependencyProperty.Register("TrackedAircraft", typeof(ObservableCollection<AircraftModel>), typeof(FlightPlotLayer), new PropertyMetadata(new ObservableCollection<AircraftModel>()));


        public FlightPlotLayer()
        {
            Loaded += AircraftPlotControl_Loaded;
        }

        private void AircraftPlotControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            
            MapCanvas.ZoomChanged += MapCanvas_viewChanged;
            MapCanvas.PanChanged += MapCanvas_viewChanged;

            

            TrackedAircraft.CollectionChanged += TrackedAircraft_CollectionChanged;

        }

        private void TrackedAircraft_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    addNewAircraft(e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    removeAircraft(e.OldItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Replace:
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                    break;
                default:
                    break;
            }
        }

        private void removeAircraft(IList oldItems)
        {
            foreach (object o in oldItems)
            {
                AircraftModel modelToRemove = o as AircraftModel;

                UIElement elementToRemove = null;

                foreach (UIElement el in this.Children)
                {
                    AircraftInfoPlot aip = el as AircraftInfoPlot;
                    if (aip != null)
                    {
                        if (aip.AircraftInfo.AircraftData.Icao24.Equals(modelToRemove.AircraftData.Icao24))
                        {
                            elementToRemove = aip;
                            break;
                        }
                    }
                }

                if (elementToRemove != null)
                {
                    this.Children.Remove(elementToRemove);
                }
            }
        }

        private void addNewAircraft(IList newItems)
        {
            foreach(object o in newItems)
            {
                AircraftModel model = o as AircraftModel;
                if (model == null) throw new InvalidCastException("Cannot cast to aircraftmodel");

                AircraftInfoPlot aip = new AircraftInfoPlot();
                aip.AircraftInfo = model;
                aip.LonLatChanged += Aip_LonLatChanged;
                updatePosition(aip);
                this.Children.Add(aip);
            }
        }

        private void Aip_LonLatChanged(object sender, EventArgs e)
        {
            AircraftInfoPlot aip = sender as AircraftInfoPlot;

            this.Dispatcher.Invoke(() => updatePosition(aip));
        }

        private void updatePosition(AircraftInfoPlot aip)
        {
            if ((aip.AircraftInfo.AircraftData.Longitude == null) || (aip.AircraftInfo.AircraftData.Latitude == null))
            {
                aip.Visibility = Visibility.Hidden;
                return;
            }
            else
            {
                aip.Visibility = Visibility.Visible;
            }

            Point xy = MapCanvas.GetScreenCoordinatesFromLatLon(new LatLon(aip.AircraftInfo.AircraftData.Longitude.Value, aip.AircraftInfo.AircraftData.Latitude.Value));

            Canvas.SetLeft(aip, xy.X);
            Canvas.SetTop(aip, xy.Y);
        }

        private void MapCanvas_viewChanged(object sender, EventArgs e)
        {
            foreach(UIElement el in this.Children)
            {
                AircraftInfoPlot aip = el as AircraftInfoPlot;
                if (aip != null)
                {
                    updatePosition(aip);
                }
            }
        }

    }
}
