using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.AdsbHandling.Settings
{
    [XmlRoot]
    public class NetworkListenerSettings
    {
        [Description("Sets the server port to connect to (default 30002)")]
        [Category("Network")]
        //[DefaultValue(30002)]
        [Browsable(true)]
        [XmlElement]
        public int ServerPort { get; set; }

        [Description("Sets the Server IP address")]
        [Category("Network")]
        //[DefaultValue("127.0.0.1")]
        [Browsable(true)]
        [XmlElement]
        public string ServerIP { get; set; }

        public NetworkListenerSettings()
        {
            ServerPort = 30002;
            ServerIP = "192.168.2.150";
        }

        public override string ToString()
        {
            return "Network ADS-B receiver settings";
        }
    }
}
