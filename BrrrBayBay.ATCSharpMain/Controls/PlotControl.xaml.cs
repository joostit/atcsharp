using BrrrBayBay.ATCSharpMain.Controls;
using BrrrBayBay.Geography;
using BrrrBayBay.WpfMapControlLib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// Interaction logic for AircraftPlotControl.xaml
    /// </summary>
    public partial class PlotControl : UserControl, INotifyPropertyChanged
    {

        public ObservableCollection<AircraftModel> TrackedAircraft
        {
            get { return (ObservableCollection<AircraftModel>)GetValue(TrackedAircraftProperty); }
            set { SetValue(TrackedAircraftProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TrackedAircraft.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TrackedAircraftProperty =
            DependencyProperty.Register("TrackedAircraft", typeof(ObservableCollection<AircraftModel>), typeof(PlotControl), new PropertyMetadata(new ObservableCollection<AircraftModel>()));


        private int _maxDownload = -1;
        public event PropertyChangedEventHandler PropertyChanged;

        private LatLon _cursorPostion = new LatLon();

        public LatLon CursorPosition
        {
            get
            {
                return _cursorPostion;
            }
        }



        public PlotModes PlotMode
        {
            get { return (PlotModes)GetValue(PlotModeProperty); }
            set { SetValue(PlotModeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PlotMode.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PlotModeProperty =
            DependencyProperty.Register("PlotMode", typeof(PlotModes), typeof(PlotControl), new PropertyMetadata(PlotModes.Map));



        public PlotControl()
        {
            InitializeComponent();
            initializeMapControl();
            DependencyPropertyDescriptor.FromProperty(PlotModeProperty, typeof(PlotControl)).AddValueChanged(this, PlotModeChangedHandler);

            Loaded += PlotControl_Loaded;
        }

        private void PlotControl_Loaded(object sender, RoutedEventArgs e)
        {
            //mapCanvas.getLatLonForScreenCoordinate
        }

        private void PlotModeChangedHandler(object sender, EventArgs e)
        {

            mapCanvas.IsDrawMapEnabled = PlotMode == PlotModes.Map;
            radarPlot.Visibility = (PlotMode == PlotModes.Radar) ? Visibility.Visible : Visibility.Hidden;

            switch (PlotMode)
            {
                case PlotModes.Map:
                    mapCanvas.IsDrawMapEnabled = true;
                    break;
                case PlotModes.Radar:
                    break;
                default:
                    throw new Exception("Unsupported plot mode: " + PlotMode.ToString());
            }
        }


        private void initializeMapControl()
        {
            TileGenerator.DownloadCountChanged += this.OnDownloadCountChanged;
        }

        private void OnDownloadCountChanged(object sender, EventArgs e)
        {
            if (this.Dispatcher.Thread != Thread.CurrentThread)
            {
                this.Dispatcher.BeginInvoke(new Action(() => this.OnDownloadCountChanged(sender, e)), null);
                return;
            }
            if (TileGenerator.DownloadCount != 0)
            {
                if (_maxDownload < TileGenerator.DownloadCount)
                {
                    _maxDownload = TileGenerator.DownloadCount;
                }
            }
        }


        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void testButton_Click(object sender, RoutedEventArgs e)
        {
            mapCanvas.IsDrawMapEnabled = !mapCanvas.IsDrawMapEnabled;
        }

        private void mapCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point screenLoc = new Point(e.GetPosition(mapCanvas).X, e.GetPosition(mapCanvas).Y);
            Point mapLoc = mapCanvas.GetLocation(screenLoc);

            updateCursorPosition(new LatLon(mapLoc.X, mapLoc.Y));
        }


        private void mapCanvas_MouseLeave(object sender, MouseEventArgs e)
        {
            updateCursorPosition(null);
        }

        private void updateCursorPosition(LatLon pos)
        {
            _cursorPostion = pos;
            raisePropertyChanged("CursorPosition");
        }

    }
}
