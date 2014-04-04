using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.ATCSharp.Settings
{
    [XmlRoot]
    public class FieldSettings
    {
        [XmlElement]
        public double Lattitude { get; set; }

        [XmlElement]
        public double Longtitude { get; set; }

        [XmlElement]
        public double QFE { get; set; }

        [XmlElement]
        public double Elevation { get; set; }

        public FieldSettings()
        {
            Longtitude = 6.878486;
            Lattitude = 52.270276;
            QFE = 1013.2;
            Elevation = 0;
        }
    }
}
