using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.AdsbHandling.Settings
{
    [XmlRoot]
    public class NetworkListenerSettings
    {
        [XmlElement]
        public int ServerPort { get; set; }

        [XmlElement]
        public string ServerIP { get; set; }

        public NetworkListenerSettings()
        {
            ServerPort = 30002;
            ServerIP = "127.0.0.1";
        }
    }
}
