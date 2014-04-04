using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.ATCSharp.Settings
{
    [XmlRoot]
    public class RuntimeSettings
    {
        [XmlElement]
        public AircraftPlotSettings PlotSettings { get; set; }

        [XmlElement]
        public FieldSettings LocalField { get; set; }

        public RuntimeSettings()
        {
            PlotSettings = new AircraftPlotSettings();
            LocalField = new FieldSettings();
        }

    }
}
