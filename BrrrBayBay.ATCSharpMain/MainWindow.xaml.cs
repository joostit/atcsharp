using BrrrBayBay.ATCSharpMain.Settings;
using BrrrBayBay.WpfMapControlLib;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public const string SettingsFile = "ATCSharp_settings.xml";

        public ATCSharpConfig Settings { get; set; }

        public RealTimeDataHub RealTimeHub
        {
            get; set;
        }

        //public RealTimeDataHub RealTimeHub
        //{
        //    get { return (RealTimeDataHub)GetValue(RealTimeHubProperty); }
        //    set { SetValue(RealTimeHubProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for RealTimeHub.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty RealTimeHubProperty =
        //    DependencyProperty.Register("RealTimeHub", typeof(RealTimeDataHub), typeof(MainWindow), new PropertyMetadata(null));



        public MainWindow()
        {
            InitializeComponent();
            RealTimeHub = new RealTimeDataHub();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Task initTask = new Task(doInitialisationAsync);
            configureListViewBinding();
            initTask.Start();
        }

        private void configureListViewBinding()
        {
            aircraftListView.TrackedAircraft = RealTimeHub.TrackedAircraft;
        }

        private async void doInitialisationAsync()
        {
            await loadSettings();

            bool error = await initAdsbConnection();

        }

        private async Task<bool> initAdsbConnection()
        {
            
            Exception error = await Task.Run(() => RealTimeHub.Start(Settings.TrackingSettings));

            if(error != null)
            {
                MessageBox.Show(error.ToString());
                RealTimeHub.Reset();
                RealTimeHub = null;
            }
            
            return error == null;
        }


        private async Task<bool> loadSettings()
        {
            Settings = await Task.Run(() => loadOrCreateSettings());
            return Settings != null;
        }


        private ATCSharpConfig loadOrCreateSettings()
        {
            ATCSharpConfig retVal = new ATCSharpConfig();
            if (File.Exists(SettingsFile))
            {
                retVal = ATCSharpConfig.Load(SettingsFile);
            }
            else
            {
                retVal = new ATCSharpConfig();
                try
                {
                    retVal.SaveToFile(SettingsFile);
                }
                catch { }
            }
            return retVal;
        }


    }
}
