using BrrrBayBay.Geography;
using System;
using System.Windows;

namespace BrrrBayBay.ATCSharp.Common
{
    public interface IMapPlot
    {
        event EventHandler ZoomChanged;
        event EventHandler PanChanged;
        LatLon getLatLonForScreenCoordinate(Point screenCoordinates);
        double getMetersFromPixels(double pixels);
        double getPixelsFromMeters(double meters);
        Point GetScreenCoordinatesFromLatLon(LatLon latlon);
    }
}