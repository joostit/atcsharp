using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AdsbHandling.MessageParsing
{
    /// <summary>
    /// The class that carries information to the background message processing and dispatch queue.
    /// </summary>
    /// <remarks>
    /// All fields are mutually exclusive.
    /// </remarks>
    public class MessageDispatch
    {
        /// <summary>
        /// The ModeS message event args.
        /// </summary>
        public ModeSMessageEventArgs ModeSMessageEventArgs;
    }
}
