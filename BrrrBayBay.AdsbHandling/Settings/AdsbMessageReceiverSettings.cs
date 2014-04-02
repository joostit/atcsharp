using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.AdsbHandling.Settings
{
    [XmlRoot]
    public class AdsbMessageReceiverSettings
    {
        [XmlElement]
        public AdsbDataSources DataSource { get; set; }

        [XmlElement]
        public NetworkListenerSettings NetworkSettings { get; set; }

        [XmlElement]
        public InternalAdsbReceiverSettings InternalReceiverSettings { get; set; }

        public AdsbMessageReceiverSettings()
        {
            DataSource = new AdsbDataSources();
            NetworkSettings = new NetworkListenerSettings();
            DataSource = AdsbDataSources.InternalReceiver;
            InternalReceiverSettings = new InternalAdsbReceiverSettings();
        }
    }
}
