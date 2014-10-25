using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib.Internals
{

    /// <summary>
    /// Defines openAir commands. See http://www.winpilot.com/UsersGuide/UserAirspace.asp
    /// </summary>
    public static class OpenAirCommands
    {
        /// <summary>
        /// Define new airspace class
        /// </summary>
        public const string AirspaceClass = "AC";

        /// <summary>
        /// Set airspace name
        /// </summary>
        public const string AirspaceName = "AN";

        /// <summary>
        /// Set airspace ceiling
        /// </summary>
        public const string AirspaceCeiling = "AH";

        /// <summary>
        /// Set airspace floor
        /// </summary>
        public const string AirspaceFloor = "AL";

        /// <summary>
        /// Set  the name label coordinate (optional)
        /// </summary>
        public const string LabelCoordinate = "AT";

        /// <summary>
        /// Variable assignment.
        /// Currently the following variables are supported:
        /// D={+|-}    sets direction for: DA and DB records
        /// '-' means counterclockwise direction; '+' is the default
        /// automatically reset to '+' at the begining of new airspace segment    
        /// X=coordinate    : sets the center for the following records: DA, DB, and DC    
        /// W=number        : sets the width of an airway in nm (NYI)
        /// Z=number         : sets zoom level at which the element becomes visible (WP version 1.130 and newer)
        /// </summary>
        public const string SetVar = "V";

        /// <summary>
        /// add polygon pointC
        /// </summary>
        public const string AddPolygonPoint = "DP";

        /// <summary>
        /// add an arc, angles in degrees, radius in nm (set center using V X=...)
        /// </summary>
        public const string AddArc = "DA";

        /// <summary>
        /// add an arc, from coordinate1 to coordinate2 (set center using V X=...)
        /// </summary>
        public const string AddPointArc = "DB";

        /// <summary>
        /// draw a circle (center taken from the previous V X=...  record, radius in nm
        /// </summary>
        public const string DrawCircle = "DC";

        /// <summary>
        /// add a segment of an airway (NYI)
        /// </summary>
        public const string AddRunwaySegment = "DY";

    }
}
