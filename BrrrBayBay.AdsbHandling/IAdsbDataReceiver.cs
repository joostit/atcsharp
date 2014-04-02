using BrrrBayBay.Receiver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AdsbHandling
{
    public interface IAdsbDataReceiver : IDisposable
    {
        event FrameReceivedEventHandler FrameReceived;

        void initialize();

        void start();

        void stop();
    }
}
