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
    /// Interaction logic for AircraftPlotPoint.xaml
    /// </summary>
    public partial class AircraftPlotPoint : UserControl
    {
        private Pen innerPen = new Pen(Brushes.Lime, 1.5);
        private Pen outerPen = new Pen(Brushes.Green, 3.5);
        private Pen shadowPen;
        private double lineLength = 15;

        private Point center = new Point(0, 0);

        private bool mouseIsDown = false;

        public event EventHandler MouseClick;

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
            get { return (double)GetValue(HeadingProperty); }
            set { SetValue(HeadingProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Heading.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty HeadingProperty =
            DependencyProperty.Register("Heading", typeof(double), typeof(AircraftPlotPoint), new PropertyMetadata(0d));


        public AircraftPlotPoint()
        {
            Brush br = new SolidColorBrush(Colors.Black);
            br.Opacity = .3;
            shadowPen = new Pen(br, 5);
            InitializeComponent();
            DependencyPropertyDescriptor.FromProperty(HeadingProperty, typeof(AircraftPlotPoint)).AddValueChanged(this, HeadingChangedHandler);
        }

        private void HeadingChangedHandler(object sender, EventArgs e)
        {
            this.InvalidateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            mouseIsDown = true;
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            mouseIsDown = false;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (mouseIsDown)
            {
                if(MouseClick != null)
                {
                    MouseClick.Invoke(this, new EventArgs());
                }
            }
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            Point lineEnd = new Point();

            lineEnd.X = Math.Sin(Heading * (Math.PI / 180)) * (lineLength);
            lineEnd.Y = -Math.Cos(Heading * (Math.PI / 180)) * (lineLength);

            Rect shadowRect = new Rect(-4, -4, 8, 8);
            Rect outerRect = new Rect(-3, -3, 6, 6);
            Rect innerRect = new Rect(-2, -2, 4, 4);

            drawingContext.DrawEllipse(shadowPen.Brush, shadowPen, center, 4, 4);
            drawingContext.DrawLine(shadowPen, center, lineEnd);

            drawingContext.DrawEllipse(outerPen.Brush, outerPen, center, 3, 3);
            drawingContext.DrawLine(outerPen, center, lineEnd);

            drawingContext.DrawEllipse(innerPen.Brush, innerPen, center, 2, 2);
            drawingContext.DrawLine(innerPen, center, lineEnd);
        }
    }
}
