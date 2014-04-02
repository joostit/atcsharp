using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.AdsbHandling.Settings
{
    [XmlRoot]
    public class InternalAdsbReceiverSettings
    {
        [XmlElement]
        public bool UseTunerAgc { get; set; }

        [XmlElement]
        public int ConfidenceLevel { get; set; }

        [XmlElement]
        public int Timeout { get; set; }

        [XmlElement]
        public bool UserRtlAgc { get; set; }

        [XmlElement]
        public int DeviceIndex { get; set; }

        public InternalAdsbReceiverSettings()
        {
            UserRtlAgc = true;
            UserRtlAgc = false;
            ConfidenceLevel = 4;
            Timeout = 120;
            DeviceIndex = 0;
        }
    }
}
