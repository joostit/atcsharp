using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BrrrBayBay.ATCSharp.Settings
{
    [XmlRoot]
    public class AircraftPlotSettings
    {

        [Description("Sets the way aircraft are drawn.")]
        //[DefaultValue(AircraftPlotTypes.Map)]
        [Category("Plotting")]
        [Browsable(true)]
        [XmlElement]
        public AircraftPlotTypes PlotType { get; set; }

        public AircraftPlotSettings()
        {
            PlotType = AircraftPlotTypes.Map;
        }

        public override string ToString()
        {
            return "Aircraft plotting settings";
        }
    }
}
