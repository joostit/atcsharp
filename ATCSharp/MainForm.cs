using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATCSharp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            longtitudeBox.DataBindings.Add(new Binding("Text", map, "Longtitude"));
            LattitudeBox.DataBindings.Add(new Binding("Text", map, "Lattitude"));
            zoomLevelBox.DataBindings.Add(new Binding("Text", map, "ZoomLevel"));
            applyButton.DataBindings.Add(new Binding("Enabled", map, "InvokeRequired"));
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            map.RedrawMap();
        }
    }
}
