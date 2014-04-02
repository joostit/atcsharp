using BrrrBayBay.AdsbHandling.Settings;
using BrrrBayBay.Receiver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AdsbHandling
{
    public unsafe class InternalAdsbReceiver : IAdsbDataReceiver
    {
        public event Receiver.FrameReceivedEventHandler FrameReceived;

        private AdsbBitDecoder decoder;
        private RtlSdrIO _rtlDevice;
        InternalAdsbReceiverSettings Settings;

        public InternalAdsbReceiver()
        {
            decoder = new AdsbBitDecoder();
            _rtlDevice = new RtlSdrIO();
        }

        private void receiver_FrameReceived(object sender, FrameReceivedEventArgs e)
        {
            if (FrameReceived != null)
            {
                FrameReceived.Invoke(this, e);
            }
        }

        public void initialize(InternalAdsbReceiverSettings settings)
        {
            this.Settings = settings;

            decoder.FrameReceived += receiver_FrameReceived;
            decoder.ConfidenceLevel = Settings.ConfidenceLevel;
            decoder.Timeout = Settings.Timeout;

            _rtlDevice.Device.UseTunerAGC = Settings.UseTunerAgc;
            _rtlDevice.Device.UseRtlAGC = Settings.UserRtlAgc;
            _rtlDevice.Device.UseOffsetTuning = false;

            _rtlDevice.Open();
            var devices = DeviceDescription.GetActiveDevices();
        }

        public void initialize()
        {
            initialize(new InternalAdsbReceiverSettings());
        }

        public void start()
        {
            var tmp = getDevices();
            DeviceDescription device = tmp[Settings.DeviceIndex];

            if (device != null)
            {
                try
                {
                    _rtlDevice.SelectDevice(device.Index);
                    _rtlDevice.Frequency = 1090000000;
                    _rtlDevice.Device.Samplerate = 2000000;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error starting device: " + ex.Message);
                }
            }
            _rtlDevice.Start(rtl_SamplesAvailable);
        }

        private void rtl_SamplesAvailable(object sender, Complex* buf, int length)
        {
            for (var i = 0; i < length; i++)
            {
                var real = buf[i].Real;
                var imag = buf[i].Imag;

                var mag = real * real + imag * imag;

                decoder.ProcessSample(mag);
            }
        }

        public void stop()
        {
            try
            {
                _rtlDevice.Stop();
            }
            catch { }
        }

        public List<DeviceDescription> getDevices()
        {
            return new List<DeviceDescription>(DeviceDescription.GetActiveDevices());
        }

        public void Dispose()
        {
            try
            {
                _rtlDevice.Dispose();
            }
            catch { }
        }
    }
}
