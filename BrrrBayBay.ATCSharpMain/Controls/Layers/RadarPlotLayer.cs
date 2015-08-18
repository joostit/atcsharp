using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace BrrrBayBay.ATCSharpMain.Controls.Layers
{
    public class RadarPlotLayer : PlotLayerBase
    {
        private Brush mainBrush = Brushes.Green;

        private Ellipse c0 = new Ellipse();
        private Ellipse c1 = new Ellipse();
        private Ellipse c2 = new Ellipse();
        private Ellipse c3 = new Ellipse();

        private Line crossTop = new Line();
        private Line crossBottom = new Line();
        private Line crossLeft = new Line();
        private Line crossRight = new Line();

        private Label c0Label = new Label();
        private Label c1Label = new Label();
        private Label c2Label = new Label();
        private Label c3Label = new Label();

        public RadarPlotLayer()
        {
            initGraphics();
            this.Loaded += RadarPlotLayer_Loaded;
        }

        private void RadarPlotLayer_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (MapCanvas == null) throw new InvalidOperationException("The MapCanvas property should be assigned");
            MapCanvas.ZoomChanged += MapCanvas_viewChanged;
            MapCanvas.PanChanged += MapCanvas_viewChanged;
            updateGraphics();
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            updateGraphics();
        }


        private void MapCanvas_viewChanged(object sender, EventArgs e)
        {
            updateGraphics();
        }

        private void initGraphics()
        {
            c0.Stroke = mainBrush;
            c1.Stroke = mainBrush;
            c2.Stroke = mainBrush;
            c3.Stroke = mainBrush;

            crossTop.Stroke = mainBrush;
            crossBottom.Stroke = mainBrush;
            crossLeft.Stroke = mainBrush;
            crossRight.Stroke = mainBrush;

            c0Label.Foreground = mainBrush;
            c1Label.Foreground = mainBrush;
            c2Label.Foreground = mainBrush;
            c3Label.Foreground = mainBrush;

            c0Label.FontSize = 10;
            c1Label.FontSize = 10;
            c2Label.FontSize = 10;
            c3Label.FontSize = 10;

            this.Children.Add(c0);
            this.Children.Add(c1);
            this.Children.Add(c2);
            this.Children.Add(c3);

            this.Children.Add(crossTop);
            this.Children.Add(crossBottom);
            this.Children.Add(crossLeft);
            this.Children.Add(crossRight);

            this.Children.Add(c0Label);
            this.Children.Add(c1Label);
            this.Children.Add(c2Label);
            this.Children.Add(c3Label);

        }



        private void updateGraphics()
        {
            if (MapCanvas == null) return;
            Point center = new Point(this.ActualWidth / 2, this.ActualHeight / 2);

            // Get the maximum covered distance
            LatLon left = MapCanvas.getLatLonForScreenCoordinate(new Point(0, center.Y));
            LatLon right = MapCanvas.getLatLonForScreenCoordinate(new Point(this.ActualWidth, center.Y));

            double distanceKm = CoordinateConversion.GetDistanceBetweenCoordinates(left, right);
            double suitableDiameterM = getSuitableUnitLength((distanceKm * 1000) / 2);

            double c0RadiusM = suitableDiameterM;
            double c1RadiusM = suitableDiameterM * 2;
            double c2RadiusM = suitableDiameterM * 4;
            double c3RadiusM = suitableDiameterM * 8;

            // First resize the circles
            c0.Width = MapCanvas.getPixelsFromMeters(c0RadiusM * 2);
            c0.Height = c0.Width;

            c1.Width = MapCanvas.getPixelsFromMeters(c1RadiusM * 2);
            c1.Height = c1.Width;

            c2.Width = MapCanvas.getPixelsFromMeters(c2RadiusM * 2);
            c2.Height = c2.Width;

            c3.Width = MapCanvas.getPixelsFromMeters(c3RadiusM * 2);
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

    }
}
