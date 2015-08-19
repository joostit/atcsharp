using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BrrrBayBay.ATCSharpMain.Controls.Layers
{
    /// <summary>
    /// Interaction logic for AircraftInfoPlot.xaml
    /// </summary>
    public partial class AircraftInfoPlot : UserControl
    {



        public AircraftModel AircraftInfo
        {
            get { return (AircraftModel)GetValue(AircraftInfoProperty); }
            set { SetValue(AircraftInfoProperty, value); }
        }

        // Using a DependencyProperty as the backing store for AircraftInfo.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AircraftInfoProperty =
            DependencyProperty.Register("AircraftInfo", typeof(AircraftModel), typeof(AircraftInfoPlot), new PropertyMetadata(null));

        public event EventHandler LonLatChanged;

        public AircraftInfoPlot(AircraftModel aircraftInfo)
        {
            AircraftInfo = aircraftInfo;
            InitializeComponent();

            DependencyPropertyDescriptor.FromProperty(AircraftInfoProperty, typeof(AircraftInfoPlot)).AddValueChanged(this, ModelChangedHandler);
        }


        private void ModelChangedHandler(object sender, EventArgs e)
        {
            AircraftInfo.AircraftData.PropertyChanged += AircraftData_PropertyChanged;
        }

        private void AircraftData_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName.Equals(String.Empty) || e.PropertyName.Equals("Latitude") | e.PropertyName.Equals("Longitude"))
            {
                if(LonLatChanged != null)
                {
                    LonLatChanged.Invoke(this, new EventArgs());
                }
            }
        }

        private void AircraftPlotPoint_MouseClick(object sender, EventArgs e)
        {
            AircraftInfo.IsSelected = !AircraftInfo.IsSelected;
        }
    }
}
