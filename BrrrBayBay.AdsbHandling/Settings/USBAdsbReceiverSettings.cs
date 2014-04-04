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
    public class USBAdsbReceiverSettings
    {
        [Description("Sets if the tuner should use automatic gain control")]
        //[DefaultValue(true)]
        [Category("Radio receiver")]
        [Browsable(true)]
        [XmlElement]
        public bool UseTunerAgc { get; set; }

        [Description("Sets the confidence level for the receiver")]
        //[DefaultValue(4)]
        [Category("Radio receiver")]
        [Browsable(true)]
        [XmlElement]
        public int ConfidenceLevel { get; set; }

        [Description("Sets the data message timeout")]
        //[DefaultValue(true)]
        [Category("Radio receiver")]
        [Browsable(true)]
        [XmlElement]
        public int Timeout { get; set; }

        [Description("Sets automatic gain control for the RTL")]
        //[DefaultValue(false)]
        [Category("Radio receiver")]
        [Browsable(true)]
        [XmlElement]
        public bool UserRtlAgc { get; set; }

        [Description("Sets the USB device index to use")]
        //[DefaultValue(0)]
        [Category("Radio receiver")]
        [Browsable(true)]
        [XmlElement]
        public int DeviceIndex { get; set; }

        public USBAdsbReceiverSettings()
        {
            UserRtlAgc = true;
            UserRtlAgc = false;
            ConfidenceLevel = 4;
            Timeout = 120;
            DeviceIndex = 0;
        }


        public override string ToString()
        {
            return "USB ADS-B receiver settings";
        }
    }
}
