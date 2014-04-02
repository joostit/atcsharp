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

        private RuntimeAircraftDb db;

        private AircraftTrackingSettings Settings;

        public AdsbMessageReceiver Receiver
        {
            get { return receiver; }
        }


        public AircraftTracker(AircraftTrackingSettings settings)
        {
            Settings = settings;
            receiver = new AdsbMessageReceiver(Settings.AdsbReceiverSettings);
            db = new RuntimeAircraftDb();
        }

        public void initialize()
        {
            receiver.initialize();          
            receiver.AdsbMessageReceived += receiver_AdsbMessageReceived;
        }

        void receiver_AdsbMessageReceived(object sender, ModeSMessageEventArgs e)
        {
            db.processAdsbMessage(e.AdsbMessage, e.BaseStationMessage);
        }


        public void start()
        {
            receiver.Start();
        }

        public void Dispose()
        {
            receiver.Dispose();
        }
    }
}
