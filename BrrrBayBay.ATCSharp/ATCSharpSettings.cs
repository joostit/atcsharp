using BrrrBayBay.AircraftTracking;
using BrrrBayBay.Common;
using BrrrBayBay.OsmLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.ATCSharp
{

    [XmlRoot]
    public class ATCSharpSettings : XmlSettingsBase<ATCSharpSettings>
    {
        [XmlElement]
        public MapSettings MapControlSettings { get; set; }

        [XmlElement]
        public AircraftTrackingSettings TrackingSettings { get; set; }

        public ATCSharpSettings()
        {
            MapControlSettings = new MapSettings();
            TrackingSettings = new AircraftTrackingSettings();
        }

    }
}
