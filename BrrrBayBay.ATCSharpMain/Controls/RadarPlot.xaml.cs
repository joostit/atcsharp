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

namespace BrrrBayBay.ATCSharpMain.Controls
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
            this.Loaded += RadarPlot_Loaded;
        }

        private void RadarPlot_Loaded(object sender, RoutedEventArgs e)
        {
            mapCanvas = this.Parent as IMapPlot;

            if (mapCanvas == null)
            {
                throw new InvalidCastException("A RadarPlot element can only be used inside an IMapPlot element");
            }
            mapCanvas.ZoomChanged += MapCanvas_viewChanged;
            mapCanvas.PanChanged += MapCanvas_viewChanged;
            resizeCircles();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            resizeCircles();

        }

        private void MapCanvas_viewChanged(object sender, EventArgs e)
        {
            resizeCircles();
        }


        private void resizeCircles()
        {
            if (mapCanvas == null) return;
            Point center = new Point(this.ActualWidth / 2, this.ActualHeight / 2);

            // Get the maximum covered distance
            LatLon left = mapCanvas.getLatLonForScreenCoordinate(new Point(0, center.Y));
            LatLon right = mapCanvas.getLatLonForScreenCoordinate(new Point(this.ActualWidth, center.Y));

            double distanceKm = CoordinateConversion.GetDistanceBetweenCoordinates(left, right);
            double suitableDiameterM = getSuitableUnitLength((distanceKm * 1000) / 2);

            debugLabel.Content = "distanceKm = " + distanceKm.ToString();

            double c0RadiusM = suitableDiameterM;
            double c1RadiusM = suitableDiameterM * 2;
            double c2RadiusM = suitableDiameterM * 4;
            double c3RadiusM = suitableDiameterM * 8;

            // First resize the circles
            c0.Width = mapCanvas.getPixelsFromMeters(c0RadiusM * 2);
            c0.Height = c0.Width;

            c1.Width = mapCanvas.getPixelsFromMeters(c1RadiusM * 2);
            c1.Height = c1.Width;

            c2.Width = mapCanvas.getPixelsFromMeters(c2RadiusM * 2);
            c2.Height = c2.Width;

            c3.Width = mapCanvas.getPixelsFromMeters(c3RadiusM * 2);
            c3.Height = c3.Width;

            // Move the circles to the center position
            Canvas.SetLeft(c0, center.X - c0.Width / 2);
            Canvas.SetTop(c0, center.Y - c0.Height / 2);

            Canvas.SetLeft(c1, center.X - c1.Width / 2);
            Canvas.SetTop(c1, center.Y - c1.Height / 2);

            Canvas.SetLeft(c2, center.X - c2.Width / 2);
            Canvas.SetTop(c2, center.Y - c2.Height / 2);

            Canvas.SetLeft(c3, center.X - c3.Width / 2);
            Canvas.SetTop(c3, center.Y - c3.Height / 2);

            // Move the circle labels
            Canvas.SetLeft(c0Label, (center.X + 3));
            Canvas.SetTop(c0Label, (center.Y - c0.Height / 2) - 20);

            Canvas.SetLeft(c1Label, (center.X + 3));
            Canvas.SetTop(c1Label, (center.Y - c1.Height / 2) - 20);

            Canvas.SetLeft(c2Label, (center.X + 3));
            Canvas.SetTop(c2Label, (center.Y - c2.Height / 2) - 20);

            Canvas.SetLeft(c3Label, (center.X + 3));
            Canvas.SetTop(c3Label, (center.Y - c3.Height / 2) - 20);

            // Note that the values are divided by two, compared to the circle sizes. This is because we're talking about radius's here
            c0Label.Content = DistanceUtils.getLengthString(c0RadiusM);
            c1Label.Content = DistanceUtils.getLengthString(c1RadiusM);
            c2Label.Content = DistanceUtils.getLengthString(c2RadiusM);
            c3Label.Content = DistanceUtils.getLengthString(c3RadiusM);

            crossTop.X1 = center.X;
            crossTop.Y1 = 0;
            crossTop.X2 = center.X;
            crossTop.Y2 = center.Y - 10;

            crossBottom.X1 = center.X;
            crossBottom.Y1 = center.Y + 10;
            crossBottom.X2 = center.X;
            crossBottom.Y2 = this.ActualHeight;

            crossLeft.X1 = 0;
            crossLeft.Y1 = center.Y;
            crossLeft.X2 = center.X - 10;
            crossLeft.Y2 = center.Y;

            crossRight.X1 = center.X + 10;
            crossRight.Y1 = center.Y;
            crossRight.X2 = this.ActualWidth;
            crossRight.Y2 = center.Y;

        }


        /// <summary>
        /// Determines a suitable ring scale for the selected distance in meters
        /// </summary>
        /// <param name="regionM"></param>
        /// <returns></returns>
        protected int getSuitableUnitLength(double regionM)
        {
            if (regionM > 10000000) return 5000000;     // 50000 km
            if (regionM > 5000000) return 2000000;      // 2000 km
            if (regionM > 1000000) return 500000;       // 5000 km
            if (regionM > 500000) return 200000;        // 200 km
            if (regionM > 100000) return 50000;         // 500 km
            if (regionM > 50000) return 20000;          // 20 km
            if (regionM > 10000) return 5000;           // 5 km
            if (regionM > 5000) return 2000;            // 2 km
            if (regionM > 1000) return 500;             // 0.2 km
            if (regionM > 500) return 200;              // 0.1 km
            if (regionM > 100) return 50;               // 0.05 km
            return 50;                                  // 0.05 km
        }


        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }


       
    }
}
