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
    public class AdsbDataProcessorSettings 
    {
        [Description("Sets the where ADS-B data is retrieved from")]
        //[DefaultValue(AdsbDataSources.BeastOverTcp)]
        [Category("Data")]
        [Browsable(true)]
        [XmlElement]
        public AdsbDataSources DataSource { get; set; }

        [Browsable(false)]
        [XmlElement]
        public NetworkListenerSettings NetworkSettings { get; set; }

        [Browsable(false)]
        [XmlElement]
        public USBAdsbReceiverSettings InternalReceiverSettings { get; set; }

        public AdsbDataProcessorSettings()
        {
            DataSource = new AdsbDataSources();
            NetworkSettings = new NetworkListenerSettings();
            DataSource = AdsbDataSources.InternalReceiver;
            InternalReceiverSettings = new USBAdsbReceiverSettings();
        }

        public override string ToString()
        {
            return "ADSB Data processor settings"; 
        }
    }
}
