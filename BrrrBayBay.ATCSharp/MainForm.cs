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
using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.ATCSharp.Settings;
using BrrrBayBay.AirspaceLib;
using BrrrBayBay.OsmLibrary;

namespace BrrrBayBay.ATCSharp
{
    public partial class MainForm : Form
    {
        private ATCSharpSettings Settings;
        private AircraftTracker tracker;
        private System.Windows.Forms.Timer updateTimer = new System.Windows.Forms.Timer();
        private int updateInterval = 500;
        private AirspaceCollection airspaces = null;
        private string AirspaceFolder = "Airspaces\\";

        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            Settings = loadSettings();
            loadAirspaces();
            Settings.MapControlSettings.MapDataPath = "D:\\ATCSharp\\Maps";
            Settings.MapControlSettings.TileSource = OsmLibrary.TileSources.Files;
            plot.setSettings(Settings.MapControlSettings, airspaces);
            plot.RuntimeConfig = Settings.RuntimeSettings;
            plot.AircraftSelected += plot_AircraftSelected;
            plot.NewCourse += plot_NewCourse;
            plot.CursorPositionChanged += plot_CursorPositionChanged;
            updateTimer.Tick += updateTimer_Tick;
            updateTimer.Interval = updateInterval;
            aircraftListView.SetDoubleBuffered(true);
        }

        void plot_NewCourse(object sender, CourseEventArgs e)
        {
            if (e.ValidCourse)
            {
                courseBox.Text = Math.Round(e.Course, 1).ToString();
                courseDistanceBox.Text = Math.Round(e.Distance, 2).ToString();
            }
            else
            {
                courseBox.Text = "";
                courseDistanceBox.Text = "";
            }
        }

        void plot_CursorPositionChanged(object sender, MapCursorChangedEventArgs e)
        {
            if (e.IsValid)
            {
                cursorLonBox.Text = Math.Round(e.Lontitude, 6).ToString();
                cursorLatBox.Text = Math.Round(e.Latitude, 6).ToString();
            }
            else
            {
                cursorLatBox.Text = "-";
                cursorLonBox.Text = "-";
            }
        }


        void updateTimer_Tick(object sender, EventArgs e)
        {
            // Create aa copy of the database to allow changes on other threads
            List<Aircraft> craft = new List<Aircraft>(tracker.RealtimeDatabase.TrackedCraft.Values);

            ListViewItem lvi;
            foreach (Aircraft ac in craft)
            {

                lvi = aircraftListView.Items[ac.Icao24];

                if (lvi != null)
                {
                    updateListViewItem(lvi, ac);
                }
                else
                {
                    if ((ac.Longitude != null) && (ac.Latitude != null))
                    {
                        lvi = new ListViewItem();
                        lvi.Name = ac.Icao24;
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        updateListViewItem(lvi, ac);
                        aircraftListView.Items.Add(lvi);

                        plot.addAircraft(ac);
                    }
                }
            }
            plot.updateAircraft();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            initControls();
            ThreadPool.QueueUserWorkItem(initTracking);
            updateTimer.Start();

            if (Settings.RuntimeSettings.PlotSettings.PlotType == AircraftPlotTypes.Map) mapViewButton.Checked = true;
            else radarViewButton.Checked = true;
        }


        private void initTracking(object na)
        {
            try
            {
                tracker = new AircraftTracker(Settings.TrackingSettings);
                tracker.RealtimeDatabase.AircraftAdded += RealtimeDatabase_AircraftAdded;
                tracker.RealtimeDatabase.AircraftRemoved += RealtimeDatabase_AircraftRemoved;
                tracker.initialize();
                tracker.start();
            }
            catch (Exception exc)
            {
                DialogResult res = MessageBox.Show("Error while initialising aircraft tracking:\n\n" + exc.Message + "\n\n\nShow system settings? (Choosing 'No' will run the application in offline mode)", "Error", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error);

                switch (res)
                {
                    case System.Windows.Forms.DialogResult.Yes:
                        this.Invoke(new MethodInvoker(delegate()
                        {
                            showSettings(true);
                        }));
                        break;

                    case System.Windows.Forms.DialogResult.No:

                        break;

                    case System.Windows.Forms.DialogResult.Cancel:
                        this.Invoke(new MethodInvoker(delegate()
                        {
                            this.Close();
                        }));
                        break;

                    default:
                        throw new Exception("Invalid DialogResult");
                }

            }
        }

        void RealtimeDatabase_AircraftRemoved(object sender, AircraftEventArgs e)
        {
            this.Invoke(new MethodInvoker(delegate()
            {
                aircraftListView.Items.RemoveByKey(e.ICAO24);
                plot.removeAircraft(e.ICAO24);
            }));
        }

        void RealtimeDatabase_AircraftAdded(object sender, AircraftEventArgs e)
        {
            
        }

        private void updateListViewItem(ListViewItem lvi, Aircraft ac)
        {
            lvi.ForeColor = ac.Callsign != null ? SystemColors.ControlText : Color.Gray;
            lvi.Text = ac.Callsign != null ? ac.Callsign : "ICAO24: " + ac.Icao24;
            lvi.SubItems[1].Text = ac.BarometricAltitude != null ? ac.BarometricAltitude.Value.ToString() : "";
            lvi.SubItems[2].Text = ac.GroundSpeed != null ? ac.GroundSpeed.Value.ToString() : "";
            lvi.SubItems[3].Text = ac.Track != null ? ac.Track.Value.ToString() : "";
        }


        private void initControls()
        {
            centerLongtitudeBox.DataBindings.Add(new Binding("Text", plot, "Longtitude"));
            centerLatitudeBox.DataBindings.Add(new Binding("Text", plot, "Latitude"));
            zoomLevelBox.DataBindings.Add(new Binding("Text", plot, "ZoomLevel"));
        }


        private void loadAirspaces()
        {
            string[] files = Directory.GetFiles(AirspaceFolder);
            
            OpenAirHandler oah = new OpenAirHandler();

            foreach (string path in files)
            {
                try
                {
                    oah.Load(path);
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Error while loading OpenAir airspace file'" + Path.GetFileName(path) + "':\n" + exc.Message, "Airspace definition error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            airspaces = oah.Airspaces;
        }


        private ATCSharpSettings loadSettings()
        {
            ATCSharpSettings retVal = new ATCSharpSettings();
            if (File.Exists(Program.SettingsFile))
            {
                retVal = ATCSharpSettings.Load(Program.SettingsFile);
            }
            else
            {
                retVal = new ATCSharpSettings();
                try
                {
                    retVal.SaveToFile(Program.SettingsFile);
                }
                catch { }
            }
            return retVal;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void systemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showSettings(false);
        }

        private void showSettings(bool forceRestart)
        {
            Settings.SaveToFile(Program.SettingsFile);
            SystemSettingsForm frm = new SystemSettingsForm();
            frm.SettingsFile = Program.SettingsFile;
            DialogResult res = frm.ShowDialog(this);
            frm.Dispose();
            if ((res == System.Windows.Forms.DialogResult.OK) || forceRestart)
            {
                MessageBox.Show("The appplication needs to be restarted.", "Restart required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Program.RestartAfterClose = true;
                this.Close();
            }
        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            updateTimer.Dispose();
            tracker.Dispose();
        }

        private void radarViewButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radarViewButton.Checked)
            {
                mousePlotCourseButton.Checked = true;
                mouseDragMapButton.Enabled = false;
                Settings.RuntimeSettings.PlotSettings.PlotType = AircraftPlotTypes.Radar;
                plot.ApplyPlotSettings();
            }
        }

        private void mapViewButton_CheckedChanged(object sender, EventArgs e)
        {
            if (mapViewButton.Checked)
            {
                Settings.RuntimeSettings.PlotSettings.PlotType = AircraftPlotTypes.Map;
                mouseDragMapButton.Enabled = true;
                plot.ApplyPlotSettings();
            }  
        }

        private void aircraftListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (aircraftListView.SelectedItems.Count == 0)
            {
                plot.deselectAllAircraft();
            }
            else
            {
                plot.selectSingleAircraft(aircraftListView.SelectedItems[0].Name);
            }
        }


        void plot_AircraftSelected(object sender, AircraftSelectedEventArgs e)
        {
            if (e.HasSelectection)
            {
                aircraftListView.Items[e.ICAO24].Selected = true;
            }
            else
            {
                aircraftListView.SelectedItems.Clear();
            }
        }

        private void zoomInButton_Click(object sender, EventArgs e)
        {
            plot.ZoomIn();
        }

        private void zoomOutButton_Click(object sender, EventArgs e)
        {
            plot.ZoomOut();
        }

        private void traceAllCheck_CheckedChanged(object sender, EventArgs e)
        {
            plot.DrawAllTraces = traceAllCheck.Checked;
        }

        private void mouseModeButton_CheckedChanged(object sender, EventArgs e)
        {
            if (mouseDragMapButton.Checked)
            {
                plot.MouseDragMode = ChartMouseModes.MoveMap;
            }

            if (mousePlotCourseButton.Checked)
            {
                plot.MouseDragMode = ChartMouseModes.CoursePlot;
            }
        }

        
    }
}
