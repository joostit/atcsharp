using BrrrBayBay.WpfMapControlLib;
using System;
using System.Collections.Generic;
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
    public partial class AircraftPlotControl : UserControl
    {

        private int _maxDownload = -1;

        public AircraftPlotControl()
        {
            InitializeComponent();
            initializeMapControl();
        }

        private void initializeMapControl()
        {
            TileGenerator.CacheFolder = @"ImageCache";
            TileGenerator.DownloadCountChanged += this.OnDownloadCountChanged;
            TileGenerator.DownloadError += this.OnDownloadError;
        }

        private void OnDownloadCountChanged(object sender, EventArgs e)
        {
            if (this.Dispatcher.Thread != Thread.CurrentThread)
            {
                this.Dispatcher.BeginInvoke(new Action(() => this.OnDownloadCountChanged(sender, e)), null);
                return;
            }
            if (TileGenerator.DownloadCount == 0)
            {
                //this.label.Visibility = Visibility.Hidden;
                //this.progress.Visibility = Visibility.Hidden;
                //_maxDownload = -1;
            }
            else
            {
                //this.errorBar.Visibility = Visibility.Collapsed;

                if (_maxDownload < TileGenerator.DownloadCount)
                {
                    _maxDownload = TileGenerator.DownloadCount;
                }
             //   this.progress.Value = 100 - (TileGenerator.DownloadCount * 100.0 / _maxDownload);
             //   this.progress.Visibility = Visibility.Visible;
             //   this.label.Text = string.Format(
             //       CultureInfo.CurrentUICulture,
             //       "Downloading {0} item{1}",
             //       TileGenerator.DownloadCount,
             //       TileGenerator.DownloadCount != 1 ? 's' : ' ');
             //   this.label.Visibility = Visibility.Visible;
            }
        }

        private void OnDownloadError(object sender, EventArgs e)
        {
            if (this.Dispatcher.Thread != Thread.CurrentThread)
            {
                this.Dispatcher.BeginInvoke(new Action(() => this.OnDownloadError(sender, e)), null);
                return;
            }

            //this.errorBar.Text = "Unable to contact the server to download map data.";
            //this.errorBar.Visibility = Visibility.Visible;
        }
    }
}
