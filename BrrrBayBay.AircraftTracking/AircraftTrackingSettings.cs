using BrrrBayBay.AdsbHandling.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.AircraftTracking
{
    [XmlRoot]
    public class AircraftTrackingSettings
    {
        [XmlElement]
        public AdsbMessageReceiverSettings AdsbReceiverSettings { get; set; }

        public AircraftTrackingSettings()
        {
            AdsbReceiverSettings = new AdsbMessageReceiverSettings();
        }
    }
}
