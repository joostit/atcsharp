using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.Geography
{
    public class LatLon
    {
        public double Latitude { get; set; }
        public double Longtitude { get; set; }

        public double LongitudeRad
        {
            get
            {
                return CoordinateConversion.ConvertToRadians(Longtitude);
            }
            set
            {
                Longtitude = CoordinateConversion.ConvertFromRadians(value);
            }
        }

        public double LatitudeRad
        {
            get
            {
                return CoordinateConversion.ConvertToRadians(Latitude);
            }
            set
            {
                Latitude = CoordinateConversion.ConvertFromRadians(value);
            }
        }
        
        public LatLon()
        {

        }

        public LatLon(double lon, double lat)
        {
            Latitude = lat;
            Longtitude = lon;
        }

        public override string ToString()
        {
            return Latitude.ToString(CultureInfo.InvariantCulture) + ", " + Longtitude.ToString(CultureInfo.InvariantCulture);
        }

    }
}
