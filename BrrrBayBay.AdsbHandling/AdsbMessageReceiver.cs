
using BrrrBayBay.Receiver;
using BrrrBayBay.AdsbHandling;
using BrrrBayBay.AdsbHandling.MessageParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BrrrBayBay.AdsbHandling.Settings;

namespace BrrrBayBay.AdsbHandling
{
    public unsafe class AdsbMessageReceiver : IDisposable
    {
        private readonly AdsbDataParser dataParser = new AdsbDataParser();

        private bool _isDecoding = false;
        private BackgroundThreadQueue<FrameReceivedEventArgs> frameProcessingQueue;
        private IAdsbDataReceiver dataReceiver;
        public event ModeSMessageEventHandler AdsbMessageReceived;
        private AdsbDataProcessorSettings Settings;

        public AdsbMessageReceiver(AdsbDataProcessorSettings settings)
        {
            Settings = settings;

            switch (Settings.DataSource)
            {
                case AdsbDataSources.InternalReceiver:
                    dataReceiver = new InternalAdsbReceiver();
                    break;
                case AdsbDataSources.BeastOverTcp:
                    dataReceiver = new NetworkListener();
                    break;
                default:
                    break;
            }

            dataReceiver.FrameReceived += receiver_FrameReceived;
            dataParser.MessageReceived += dataParser_MessageReceived;

            frameProcessingQueue = new BackgroundThreadQueue<FrameReceivedEventArgs>("FrameProcessingQueue", false);
            frameProcessingQueue.StartBackgroundThread(processFrameFromQueue, processFrameFromQueueException);
        }

        public void initialize()
        {
            switch (Settings.DataSource)
            {
                case AdsbDataSources.InternalReceiver:
                    ((InternalAdsbReceiver)dataReceiver).initialize(Settings.InternalReceiverSettings);
                    break;
                case AdsbDataSources.BeastOverTcp:
                    ((NetworkListener)dataReceiver).initialize(Settings.NetworkSettings);
                    break;
                default:
                    break;
            }

            HeartbeatService.Singleton.Start();
        }

        void dataParser_MessageReceived(object sender, ModeSMessageEventArgs e)
        {
            if (AdsbMessageReceived != null)
            {
                AdsbMessageReceived.Invoke(this, e);
            }
        }

        

        private void receiver_FrameReceived(object sender, FrameReceivedEventArgs e)
        {
            frameProcessingQueue.Enqueue(e);
        }


        private void processFrameFromQueue(FrameReceivedEventArgs e)
        {
            dataParser.processReceivedBytes(e.Frame, e.ActualLength);
        }

        private void processFrameFromQueueException(Exception exc)
        {
            throw exc;
        }


        public void Start()
        {
            if (!_isDecoding)
            {
                dataReceiver.start();
                _isDecoding = true;
            }
            else
            {
                throw new Exception("Cannot start decoding, while already decoding");
            }
        }


        public void stop()
        {
            _isDecoding = false;
            dataReceiver.stop();
        }


        public void Dispose()
        {
            AdsbMessageReceived = null;
            frameProcessingQueue.Dispose();

            if (_isDecoding)
            {
                stop();
            }
            dataReceiver.Dispose();
        }
    }
}
