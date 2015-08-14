using BrrrBayBay.Geography;
using BrrrBayBay.WpfMapControlLib;
using System;
using System.Collections.Generic;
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

namespace BrrrBayBay.ATCSharpMain
{
    /// <summary>
    /// Interaction logic for AircraftPlotControl.xaml
    /// </summary>
    public partial class AircraftPlotControl : UserControl, INotifyPropertyChanged
    {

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

        public AircraftPlotControl()
        {
            InitializeComponent();
            initializeMapControl();
        }

        private void initializeMapControl()
        {
            TileGenerator.CacheFolder = @"MapCache";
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
