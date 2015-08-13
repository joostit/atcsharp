using BrrrBayBay.ATCSharp.Common;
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

namespace BrrrBayBay.ATCSharpMain
{
    /// <summary>
    /// Interaction logic for RadarPlot.xaml
    /// </summary>
    public partial class RadarPlot : UserControl, INotifyPropertyChanged
    {

        private IMapPlot mapCanvas;

        public RadarPlot()
        {
            InitializeComponent();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            resizeCircles();

        }


        

        private void resizeCircles()
        {
            Canvas.SetLeft(centerCircle, this.ActualWidth / 2 - centerCircle.Width / 2);
            Canvas.SetTop(centerCircle, this.ActualHeight / 2 - centerCircle.Width / 2);

            Canvas.SetLeft(c1, this.ActualWidth / 2 - c1.Width / 2);
            Canvas.SetTop(c1, this.ActualHeight / 2 - c1.Width / 2);

            Canvas.SetLeft(c2, this.ActualWidth / 2 - c2.Width / 2);
            Canvas.SetTop(c2, this.ActualHeight / 2 - c2.Width / 2);

            Canvas.SetLeft(c3, this.ActualWidth / 2 - c3.Width / 2);
            Canvas.SetTop(c3, this.ActualHeight / 2 - c3.Width / 2);
        }

        private void raisePropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            mapCanvas = this.Parent as IMapPlot;

            if(mapCanvas == null)
            {
                throw new InvalidCastException("A RadarPlot element can only be used inside an IMapPlot element");
            }

            resizeCircles();
        }
    }
}
