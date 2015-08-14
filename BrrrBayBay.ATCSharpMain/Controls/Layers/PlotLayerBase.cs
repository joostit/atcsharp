using BrrrBayBay.ATCSharp.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BrrrBayBay.ATCSharpMain.Controls.Layers
{
    public class PlotLayerBase : Canvas
    {

        public IMapPlot MapCanvas
        {
            get { return (IMapPlot)GetValue(MapCanvasProperty); }
            set { SetValue(MapCanvasProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MapCanvas.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MapCanvasProperty =
            DependencyProperty.Register("MapCanvas", typeof(IMapPlot), typeof(PlotLayerBase), new PropertyMetadata(null));


        public PlotLayerBase()
        {
            Loaded += PlotLayerBase_Loaded;
        }

        private void PlotLayerBase_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this)) return;
            if (MapCanvas == null)
            {
                throw new InvalidOperationException("MapCanvas seeds a valid IMapPlot object");
            }
        }
    }
}
