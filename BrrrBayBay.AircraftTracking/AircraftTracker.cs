using BrrrBayBay.AdsbHandling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrrrBayBay.AircraftTracking
{
    /// <summary>
    /// Allows to track aircraft by processing ADSB and ModeS messages
    /// </summary>
    public class AircraftTracker : IDisposable
    {
        private AdsbMessageReceiver receiver;

        private volatile int receivedMessages = 0;
        private List<int> messagesPerSecondList = new List<int>();
        private const int maxMsgPerSecLength = 10;

        private System.Threading.Timer statisticsTimer;

        public event EventHandler NewStatisticsAvailable;

        private int messagesPerMinute = 0;

        private object statisticsLock = new object();

        public int MessagesPerMinute
        {
            get
            {
                return messagesPerMinute;
            }
        }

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
            statisticsTimer = new Timer(statisticsTimerTick, null, 1000, 1000);
            receiver.initialize();          
            receiver.AdsbMessageReceived += receiver_AdsbMessageReceived;
        }

        void receiver_AdsbMessageReceived(object sender, ModeSMessageEventArgs e)
        {
            receivedMessages++;
            RealtimeDatabase.processAdsbMessage(e.AdsbMessage, e.BaseStationMessage);
        }

        private void statisticsTimerTick(object na)
        {
            int msgPerMinute;
            lock (statisticsLock)
            {
                double totalMessages = 0;
                int receivedMessagesSinceLastTick = receivedMessages;
                receivedMessages = 0; // We accept the race condition here
                messagesPerSecondList.Add(receivedMessagesSinceLastTick);


                while (messagesPerSecondList.Count > maxMsgPerSecLength)
                {
                    messagesPerSecondList.RemoveAt(0);
                }

                foreach (int cnt in messagesPerSecondList)
                {
                    totalMessages += cnt;
                }

                double seconds = messagesPerSecondList.Count;

                msgPerMinute = (int)Math.Round(totalMessages / seconds * 60d);

            }

            messagesPerMinute = msgPerMinute;
            if(NewStatisticsAvailable != null)
            {
                NewStatisticsAvailable.Invoke(this, new EventArgs());
            }

        }

        public void start()
        {
            receiver.Start();
        }

        public void Dispose()
        {
            statisticsTimer.Dispose();
            receiver.Dispose();
            RealtimeDatabase.Dispose();
        }
    }
}
