using BrrrBayBay.AircraftTracking;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace BrrrBayBay.ATCSharpMain
{
    public class RealTimeDataHub : INotifyPropertyChanged
    {

        private AircraftTracker tracker;

        public AircraftTrackingSettings TrackingSettings { get; set; }

        public ObservableCollection<AircraftModel> TrackedAircraft { get; }

        private object collectionLock = new object();

        public event PropertyChangedEventHandler PropertyChanged;

        private int adsbMessagesPerSecond = 0;


        private FilteringCriteria _filterCriteria;

        public FilteringCriteria FilterCriteria
        {
            get { return _filterCriteria;
            }
            set
            {
                _filterCriteria = value;
                NotifyPropertyChanged("FilterCriteria");
            }
        }


        public int ADSBMessagesPerSecond
        {
            get
            {
                return adsbMessagesPerSecond;
            }
            private set
            {
                adsbMessagesPerSecond = value;
                NotifyPropertyChanged("ADSBMessagesPerSecond");
            }
        }

        public RealTimeDataHub()
        {
            FilterCriteria = new FilteringCriteria();
            TrackedAircraft = new MultithreadObservableCollection<AircraftModel>();
        }

        public Exception Start(AircraftTrackingSettings trackingSettings)
        {
            TrackingSettings = trackingSettings;

            try
            {
                tracker = new AircraftTracker(TrackingSettings);
                tracker.RealtimeDatabase.AircraftAdded += RealtimeDatabase_AircraftAdded;
                tracker.RealtimeDatabase.AircraftRemoved += RealtimeDatabase_AircraftRemoved;
                tracker.NewStatisticsAvailable += Tracker_NewStatisticsAvailable;
                tracker.initialize();
                tracker.start();
            }
            catch (Exception exc)
            {
                return exc;
            }

            return null;
        }

        private void Tracker_NewStatisticsAvailable(object sender, EventArgs e)
        {
            ADSBMessagesPerSecond = tracker.MessagesPerSecond;
        }

        private void RealtimeDatabase_AircraftRemoved(object sender, AircraftEventArgs e)
        {
            lock (collectionLock)
            {
                TrackedAircraft.Remove(TrackedAircraft.Where(i => i.AircraftData.Icao24 == e.ICAO24).Single());
            }
        }

        private void RealtimeDatabase_AircraftAdded(object sender, AircraftEventArgs e)
        {
            AircraftModel model = new AircraftModel();
            model.FilterCriteria = FilterCriteria;
            model.AircraftData = tracker.RealtimeDatabase.TrackedCraft[e.ICAO24];
            lock (collectionLock)
            {
                TrackedAircraft.Add(model);
            }
        }

        public void Reset()
        {
            TrackedAircraft.Clear();
            TrackingSettings = null;
            if(tracker != null)
            {
                try
                {
                    tracker.Dispose();
                }
                catch { }
                tracker = null;
            }
        }

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
