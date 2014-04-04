using BrrrBayBay.AdsbHandling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AircraftTracking
{
    /// <summary>
    /// Allows to track aircraft by processing ADSB and ModeS messages
    /// </summary>
    public class AircraftTracker : IDisposable
    {
        private AdsbMessageReceiver receiver;

        public RuntimeAircraftDb RealtimeDatabase
        {
            get;
            private set;
        }

        private AircraftTrackingSettings Settings;

        public AdsbMessageReceiver Receiver
        {
            get { return receiver; }
        }


        public AircraftTracker(AircraftTrackingSettings settings)
        {
            Settings = settings;
            receiver = new AdsbMessageReceiver(Settings.AdsbReceiverSettings);
            RealtimeDatabase = new RuntimeAircraftDb();
        }

        public void initialize()
        {
            receiver.initialize();          
            receiver.AdsbMessageReceived += receiver_AdsbMessageReceived;
        }

        void receiver_AdsbMessageReceived(object sender, ModeSMessageEventArgs e)
        {
            RealtimeDatabase.processAdsbMessage(e.AdsbMessage, e.BaseStationMessage);
        }


        public void start()
        {
            receiver.Start();
        }

        public void Dispose()
        {

            receiver.Dispose();
            RealtimeDatabase.Dispose();
        }
    }
}
