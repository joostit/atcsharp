using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.Receiver
{
    public delegate void FrameReceivedEventHandler(Object sender, FrameReceivedEventArgs e);

    public class FrameReceivedEventArgs
    {
        public byte[] Frame{get;set;}
        public int ActualLength { get; set; }


        public FrameReceivedEventArgs(byte[] frame, int actualLength)
        {
            Frame = frame;
            ActualLength = actualLength;
        }

        public FrameReceivedEventArgs()
        {

        }
    }
}
