using System;
using System.Collections.Generic;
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

namespace BrrrBayBay.ATCSharpMain.Controls
{
    /// <summary>
    /// Interaction logic for AircraftPlotPoint.xaml
    /// </summary>
    public partial class AircraftPlotPoint : UserControl
    {
        private Pen innerPen = new Pen(Brushes.Lime, 1.5);
        private Pen outerPen = new Pen(Brushes.Green, 3.5);
        private double heading = 0;
        private double lineLength = 15;

        private Point center = new Point(0, 0);

        public double LineLength
        {
            get
            {
                return lineLength;
            }
            set
            {
                lineLength = value;
                this.InvalidateVisual();
            }
        }

        public double Heading
        {
            get
            {
                return heading;
            }
            set
            {
                heading = value;
                this.InvalidateVisual();
            }
        }

        public AircraftPlotPoint()
        {
            InitializeComponent();
        }

        protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            MessageBox.Show("DoubleClick");
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            Point lineEnd = new Point();

            lineEnd.X = Math.Sin(heading * (Math.PI / 180)) * (lineLength);
            lineEnd.Y = -Math.Cos(heading * (Math.PI / 180)) * (lineLength);

            Rect outerRect = new Rect(-3, -3, 6, 6);
            Rect innerRect = new Rect(-2, -2, 4, 4);

            drawingContext.DrawEllipse(outerPen.Brush, outerPen, center, 3, 3);
            drawingContext.DrawLine(outerPen, center, lineEnd);

            drawingContext.DrawEllipse(innerPen.Brush, innerPen, center, 2, 2);
            drawingContext.DrawLine(innerPen, center, lineEnd);
        }
    }
}
