using BrrrBayBay.Geography;
using System;
using System.Windows;

namespace BrrrBayBay.ATCSharp.Common
{
    public interface IMapPlot
    {
        event EventHandler ZoomChanged;
        LatLon getLatLonForScreenCoordinate(Point screenCoordinates);
        double getMetersFromPixels(double pixels);
        double getPixelsFromMeters(double meters);

    }
}