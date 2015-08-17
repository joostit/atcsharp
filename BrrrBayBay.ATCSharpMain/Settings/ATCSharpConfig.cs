using BrrrBayBay.AircraftTracking;
using BrrrBayBay.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.ATCSharpMain.Settings
{
    public class ATCSharpConfig : XmlSettingsBase<ATCSharpConfig>
    {

        [XmlElement]
        public AircraftTrackingSettings TrackingSettings { get; set; }

        public ATCSharpConfig()
        {
            TrackingSettings = new AircraftTrackingSettings();
        }

    }
}
