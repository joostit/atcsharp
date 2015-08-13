using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BrrrBayBay.ATCSharpMain
{
    /// <summary>
    /// Interaction logic for RadarPlot.xaml
    /// </summary>
    public partial class RadarPlot : UserControl, INotifyPropertyChanged
    {

        private IMapPlot mapCanvas;

        public RadarPlot()
        {
            InitializeComponent();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            resizeCircles();

        }

        private void MapCanvas_ZoomChanged(object sender, EventArgs e)
        {
            resizeCircles();
        }


        private void resizeCircles()
        {
            if (mapCanvas == null) return;

            // Get the maximum covered distance
            LatLon left = mapCanvas.getLatLonForScreenCoordinate(new Point(0, this.ActualHeight / 2));
            LatLon right = mapCanvas.getLatLonForScreenCoordinate(new Point(this.ActualWidth, this.ActualHeight / 2));

            double distanceKm = CoordinateConversion.GetDistanceBetweenCoordinates(left, right);
            debugLabel.Content = distanceKm.ToString();
            double suitableDiameterM = getSuitableUnitLength((distanceKm * 1000) / 4);

            // First resize the circles
            c0.Width = mapCanvas.getPixelsFromMeters(suitableDiameterM);
            c0.Height = c0.Width;

            c1.Width = mapCanvas.getPixelsFromMeters(suitableDiameterM * 2);
            c1.Height = c1.Width;

            c2.Width = mapCanvas.getPixelsFromMeters(suitableDiameterM * 4);
            c2.Height = c2.Width;

            c3.Width = mapCanvas.getPixelsFromMeters(suitableDiameterM * 8);
            c3.Height = c3.Width;

            // Move the cricles to the center position
            Canvas.SetLeft(c0, this.ActualWidth / 2 - c0.Width / 2);
            Canvas.SetTop(c0, this.ActualHeight / 2 - c0.Height / 2);

            Canvas.SetLeft(c1, this.ActualWidth / 2 - c1.Width / 2);
            Canvas.SetTop(c1, this.ActualHeight / 2 - c1.Height / 2);

            Canvas.SetLeft(c2, this.ActualWidth / 2 - c2.Width / 2);
            Canvas.SetTop(c2, this.ActualHeight / 2 - c2.Height / 2);

            Canvas.SetLeft(c3, this.ActualWidth / 2 - c3.Width / 2);
            Canvas.SetTop(c3, this.ActualHeight / 2 - c3.Height / 2);

            // Move the circle labels
            Canvas.SetLeft(c0Label, (this.ActualWidth / 2 - 20));
            Canvas.SetTop(c0Label, (this.ActualHeight / 2 - c0.Height / 2) - 20);

            Canvas.SetLeft(c1Label, (this.ActualWidth / 2 - 20));
            Canvas.SetTop(c1Label, (this.ActualHeight / 2 - c1.Height / 2) - 20);

            Canvas.SetLeft(c2Label, (this.ActualWidth / 2 - 20));
            Canvas.SetTop(c2Label, (this.ActualHeight / 2 - c2.Height / 2) - 20);

            Canvas.SetLeft(c3Label, (this.ActualWidth / 2 - 20));
            Canvas.SetTop(c3Label, (this.ActualHeight / 2 - c3.Height / 2) - 20);

            // Note that the values are divided by two, compared to the circle sizes. This is because we're talking about radius's here
            c0Label.Content = DistanceUtils.getLengthString(suitableDiameterM / 2);
            c1Label.Content = DistanceUtils.getLengthString(suitableDiameterM);
            c2Label.Content = DistanceUtils.getLengthString(suitableDiameterM * 2);
            c3Label.Content = DistanceUtils.getLengthString(suitableDiameterM * 4);
        }


        /// <summary>
        /// Determines a suitable ring scale for the selected distance in meters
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


        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            mapCanvas = this.Parent as IMapPlot;

            if(mapCanvas == null)
            {
                throw new InvalidCastException("A RadarPlot element can only be used inside an IMapPlot element");
            }
            mapCanvas.ZoomChanged += MapCanvas_ZoomChanged;
            resizeCircles();
        }

       
    }
}
