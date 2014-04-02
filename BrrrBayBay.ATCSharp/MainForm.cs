using BrrrBayBay.AircraftTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BrrrBayBay.ATCSharp
{
    public partial class MainForm : Form
    {
        private const string settingsFile = "ATCSharpSettings.xml";

        private ATCSharpSettings Settings;

        private AircraftTracker tracker;

        public MainForm()
        {
            InitializeComponent();
            Settings = loadSettings();
            map.setSettings(Settings.MapControlSettings);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            initControls();

            ThreadPool.QueueUserWorkItem(initTracking);
        }



        private void initTracking(object na)
        {
            tracker = new AircraftTracker(Settings.TrackingSettings);
            tracker.initialize();
            tracker.start();
        }


        private void initControls()
        {
            longtitudeBox.DataBindings.Add(new Binding("Text", map, "Longtitude"));
            LattitudeBox.DataBindings.Add(new Binding("Text", map, "Lattitude"));
            zoomLevelBox.DataBindings.Add(new Binding("Text", map, "ZoomLevel"));
            applyButton.DataBindings.Add(new Binding("Enabled", map, "InvokeRequired"));
        }


        private ATCSharpSettings loadSettings()
        {
            ATCSharpSettings retVal = new ATCSharpSettings();
            if (File.Exists(settingsFile))
            {
                retVal = ATCSharpSettings.Load(settingsFile);
            }
            else
            {
                retVal = new ATCSharpSettings();
                try
                {
                    retVal.SaveToFile(settingsFile);
                }
                catch { }
            }
            return retVal;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            map.RedrawMap();
        }
    }
}
