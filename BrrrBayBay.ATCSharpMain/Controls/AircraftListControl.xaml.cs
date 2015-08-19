using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Threading;

namespace BrrrBayBay.ATCSharpMain.Controls
{
    /// <summary>
    /// Interaction logic for AircraftListControl.xaml
    /// </summary>
    public partial class AircraftListControl : UserControl
    {

        public ObservableCollection<AircraftModel> TrackedAircraft
        {
            get { return (ObservableCollection<AircraftModel>)GetValue(TrackedAircraftProperty); }
            set { SetValue(TrackedAircraftProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TrackedAircraft.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TrackedAircraftProperty =
            DependencyProperty.Register("TrackedAircraft", typeof(ObservableCollection<AircraftModel>), typeof(AircraftListControl), new PropertyMetadata(new ObservableCollection<AircraftModel>()));


        public AircraftListControl()
        {
            InitializeComponent();
           
            Loaded += AircraftListControl_Loaded;
        }

        private void AircraftListControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                createFilter();
            }
        }

        private void createFilter()
        {
            ListCollectionView lcv = (ListCollectionView) CollectionViewSource.GetDefaultView(aircraftList.ItemsSource);
            lcv.IsLiveFiltering = true;
            lcv.LiveFilteringProperties.Add("IsVisibleInList");
            lcv.Filter = UserFilter;
        }

        private bool UserFilter(object item)
        {
            AircraftModel acm = item as AircraftModel;
            if (acm == null) return false;
            return acm.IsVisibleInList;
        }
    }
}
