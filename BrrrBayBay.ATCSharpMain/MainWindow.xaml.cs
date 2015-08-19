using BrrrBayBay.ATCSharpMain.Settings;
using BrrrBayBay.ATCSharpMain.ValueConverters;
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


        private UnitModes unitModes = UnitModes.Imperial;

        public UnitModes UnitMode
        {
            get
            {
                return unitModes;
            }
            set
            {
                unitModes = value;
                switch (UnitMode)
                {
                    case UnitModes.Imperial:
                        AltitudeConverter.AltitudeUnits = AltitudeUnits.Feet;
                        SpeedConverter.SpeedMode = SpeedModes.Knots;
                        VerticalSpeedConverter.AltitudeUnits = VerticalSpeedUnits.FeetPerMinute;
                        break;
                    case UnitModes.Metric:
                        AltitudeConverter.AltitudeUnits = AltitudeUnits.Meters;
                        SpeedConverter.SpeedMode = SpeedModes.Kmh;
                        VerticalSpeedConverter.AltitudeUnits = VerticalSpeedUnits.MetersPerSecond;
                        break;
                    default:
                        break;
                }
            }
        }
        

        public MainWindow()
        {
            this.DataContext = this;
            RealTimeHub = new RealTimeDataHub();
            InitializeComponent();            
            Loaded += MainWindow_Loaded;
            UnitMode = UnitModes.Metric;
            msgStatisticsBar.DataContext = this;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            configureBindings();
            Task initTask = new Task(doInitialisationAsync);
            initTask.Start();
        }

        private void configureBindings()
        {
            aircraftListView.TrackedAircraft = RealTimeHub.TrackedAircraft;
            aircraftPlot.TrackedAircraft = RealTimeHub.TrackedAircraft;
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
