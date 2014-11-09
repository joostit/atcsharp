using BrrrBayBay.AirspaceLib.Internals;
using BrrrBayBay.AirspaceLib.Types;
using BrrrBayBay.ATCSharp.Common;
using BrrrBayBay.Geography;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrrrBayBay.AirspaceLib
{

    /// <summary>
    /// Handles OpenAir airspace files
    /// </summary>
    public class OpenAirHandler
    {
        /// <summary>
        /// D={+|-}    sets direction for: DA and DB records.  '-' means counterclockwise direction; '+' is the default. automatically reset to '+' at the begining of new airspace segment    .
        /// </summary>
        private string var_D = null;

        /// <summary>
        /// X=coordinate    : sets the center for the following records: DA, DB, and DC
        /// </summary>
        private string var_X = null;

        /// <summary>
        /// W=number        : sets the width of an airway in nm (NYI)
        /// </summary>
        private string var_W = null;

        /// <summary>
        /// Z=number         : sets zoom level at which the element becomes visible
        /// </summary>
        private string var_Z = null;

        /// <summary>
        /// Holds the airspace which is currently being worked on
        /// </summary>
        private Airspace currentAirspace;

        /// <summary>
        /// Holds the current collection of airspaces
        /// </summary>
        private AirspaceCollection airspaces = new AirspaceCollection();

        /// <summary>
        /// Gets the collection of loaded airspaces
        /// </summary>
        public AirspaceCollection Airspaces
        {
            get
            {
                return airspaces;
            }
        }

        /// <summary>
        /// The character which identifies a comments line
        /// </summary>
        private static char commentsChar = '*';

        /// <summary>
        /// Loads an OpenAir airspace file
        /// </summary>
        /// <param name="path"></param>
        public void Load(string path)
        {

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    parseLine(line.Trim());
                }
                // Save any last airspace we were working on
                saveAndResetCurrentState();
            }


        }


        private void parseLine(string line)
        {
            if (!IsLineRelevant(line)) return;

            string startChars = line.Substring(0, 2).Trim();
            switch (startChars)
            {
                case OpenAirCommands.AirspaceClass:
                    DefineNewAirspace(line);
                    break;
                case OpenAirCommands.AirspaceName:
                    SetAirspaceName(line);
                    break;
                case OpenAirCommands.AirspaceCeiling:
                    SetAirspaceCeiling(line);
                    break;
                case OpenAirCommands.AirspaceFloor:
                    SetAirspaceFloor(line);
                    break;
                case OpenAirCommands.SetVar:
                    SetVariable(line);
                    break;
                case OpenAirCommands.AddPolygonPoint:
                    AddPolygonPoint(line);
                    break;
                case OpenAirCommands.AddArc:
                    AddArc(line);
                    break;
                case OpenAirCommands.AddPointArc:
                    AddPointArc(line);
                    break;
                case OpenAirCommands.DrawCircle:
                    DrawCircle(line);
                    break;
                case OpenAirCommands.AddRunwaySegment:
                    AddRunwaySegment(line);
                    break;

                default:
                    // Everything else is unsupported. Do nothing.
                    break;
            }

        }

        private void AddRunwaySegment(string line)
        {
            // Not supported yet
        }

        private void DrawCircle(string line)
        {
            double circleRadius = Convert.ToDouble(line.Remove(0, 2).Trim(), CultureInfo.InvariantCulture);
            LatLon center = coordinateStringToCoordinate(var_X);
            currentAirspace.BorderSections.Add(new AirspaceBorderCircle(center, CoordinateConversion.NmtoKm(circleRadius)));
        }

        private void AddPointArc(string line)
        {
            string paramString = line.Remove(0, 2).Trim();
            int splitPoint = paramString.IndexOf(',');
            string p1String = paramString.Substring(0, splitPoint).Trim();
            string p2String = paramString.Substring(splitPoint + 1).Trim();
            
            AirspaceBorderPointsArc arc = new AirspaceBorderPointsArc();

            arc.PointA = coordinateStringToCoordinate(p1String);
            arc.PointB = coordinateStringToCoordinate(p2String);
            arc.Center = coordinateStringToCoordinate(var_X);
            arc.ClockWise = !(var_D == "-");
            currentAirspace.BorderSections.Add(arc);
        }

        private void AddArc(string line)
        {
            string paramString = line.Remove(0, 2).Trim();
            string[] pars = paramString.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            AirspaceBorderArc arc = new AirspaceBorderArc();
            arc.Radius = Convert.ToDouble(pars[0].Trim(), CultureInfo.InvariantCulture);
            arc.AngleStart = Convert.ToDouble(pars[1].Trim(), CultureInfo.InvariantCulture);
            arc.AngleEnd = Convert.ToDouble(pars[2].Trim(), CultureInfo.InvariantCulture);
            arc.ClockWise = !(var_D == "-");
            arc.Center = coordinateStringToCoordinate(var_X);
            currentAirspace.BorderSections.Add(arc);
        }

        private void AddPolygonPoint(string line)
        {
            string coordString = line.Remove(0, 2).Trim();
            LatLon coord = coordinateStringToCoordinate(coordString);
            currentAirspace.BorderSections.Add(new AirspaceBorderPoint(coord));
        }

        private void SetVariable(string line)
        {
            string setVarString = line.Remove(0, 1).Trim();
            char var = setVarString.ToUpper()[0];
            string varValue = setVarString.Remove(0, 2).Trim();

            switch (var)
            {
                case 'D':
                    var_D = varValue;
                    break;
                case 'X':
                    var_X = varValue;
                    break;
                case 'W':
                    var_W = varValue;
                    break;
                case 'Z':
                    var_Z = varValue;
                    break;
                default:
                    throw new Exception("Unknown variable ID: '" + var + "'");
            }
        }

        private void SetAirspaceFloor(string line)
        {
            currentAirspace.Floor = line.Remove(0, 2).Trim();
        }

        private void SetAirspaceCeiling(string line)
        {
            currentAirspace.Ceiling = line.Remove(0, 2).Trim();
        }

        private void SetAirspaceName(string line)
        {
            currentAirspace.Name = line.Remove(0, 2).Trim();
        }

        private void DefineNewAirspace(string line)
        {
            saveAndResetCurrentState();
            currentAirspace = new Airspace();

            // remove the two command characters and whitespace
            string classType = line.ToUpper().Remove(0, 2).Trim();
            AirspaceTypes theType = AirspaceTypes.Unknown;

            switch (classType)
            {
                case "R":
                    theType = AirspaceTypes.Restricted;
                    break;
                case "Q":
                    theType = AirspaceTypes.Danger;
                    break;
                case "P":
                    theType = AirspaceTypes.Prohibited;
                    break;
                case "A":
                    theType = AirspaceTypes.ClassA;
                    break;
                case "B":
                    theType = AirspaceTypes.ClassB;
                    break;
                case "C":
                    theType = AirspaceTypes.ClassC;
                    break;
                case "D":
                    theType = AirspaceTypes.ClassD;
                    break;
                case "E":
                    theType = AirspaceTypes.ClassE;
                    break;
                case "F":
                    theType = AirspaceTypes.ClassF;
                    break;
                case "G":
                    theType = AirspaceTypes.ClassG;
                    break;
                case "GP":
                    theType = AirspaceTypes.GliderProhibited;
                    break;
                case "CTR":
                    theType = AirspaceTypes.CTR;
                    break;
                case "W":
                    theType = AirspaceTypes.WaveWindow;
                    break;
                case "TMZ":
                    theType = AirspaceTypes.TMZ;
                    break;

                default:
                    throw new Exception("Unknown airspace command '" + classType + "'");
            }
            currentAirspace.AirspaceType = theType;

        }

        /// <summary>
        /// Checks if there an airspace being currently worked on and saves it. Then it resets the current state
        /// </summary>
        private void saveAndResetCurrentState()
        {
            // first save any airspce we're currently working on
            if (currentAirspace != null)
            {
                airspaces.Add(currentAirspace);
            }

            currentAirspace = null;
            var_Z = null;
            var_X = null;
            var_W = null;
            var_D = null;
        }



        /// <summary>
        /// Returns if this line is releave, or niet (empty, or comments line)
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        private bool IsLineRelevant(string line)
        {
            if(string.IsNullOrWhiteSpace(line)) return false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (!char.IsWhiteSpace(c))
                {
                    if (c == commentsChar)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            return false;

        }


        /// <summary>
        /// Converts a coordinate string in DD:MM.mm N DD:MM.mm W format to a coordinate
        /// </summary>
        /// <param name="coordString"></param>
        /// <returns></returns>
        private LatLon coordinateStringToCoordinate(string coordString)
        {
            LatLon retVal = new LatLon();
            bool positiveLattitude = false;
            bool positiveLongtitude = false;
            int latLonSplit;

            if ((latLonSplit = coordString.IndexOf('S')) > 1)
            {

            }
            else
            {
                latLonSplit = coordString.IndexOf('N');
                positiveLattitude = true;
            }

            if (coordString.ToUpper()[coordString.Length - 1] == 'E')
            {
                positiveLongtitude = true;
            }

            string latString = coordString.Substring(0, latLonSplit).Trim();
            string lonString = coordString.Substring(latLonSplit + 1).Trim();
            lonString = lonString.Substring(0, lonString.Length - 1);   // Strip the E/W character

            retVal.Lattitude = CoordinateConversion.GetDoubleDegrees(latString);
            retVal.Longtitude = CoordinateConversion.GetDoubleDegrees(lonString);

            if (!positiveLattitude) retVal.Lattitude *= -1;
            if (!positiveLongtitude) retVal.Longtitude *= -1;

            return retVal;
        }
        

    }
}
