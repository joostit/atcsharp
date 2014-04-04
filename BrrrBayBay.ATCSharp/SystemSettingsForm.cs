using BrrrBayBay.ATCSharp.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BrrrBayBay.ATCSharp
{
    public partial class SystemSettingsForm : Form
    {

        private ATCSharpSettings settings;
        private bool isDirty = false;

        public string SettingsFile { get; set; }

        public SystemSettingsForm()
        {
            InitializeComponent();
        }


        private void SettingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                settings = ATCSharpSettings.Load(SettingsFile);
            }
            catch (Exception exc)
            {
                MessageBox.Show("Could not load settings file: " + SettingsFile + "\n\n" + exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            if (settings == null)
            {
                MessageBox.Show("Could not load settings file: " + SettingsFile, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            init();
        }

        private void init()
        {
            selectorBox.Items.Add(settings.MapControlSettings);
            selectorBox.Items.Add(settings.TrackingSettings.AdsbReceiverSettings);
            selectorBox.Items.Add(settings.TrackingSettings.AdsbReceiverSettings.InternalReceiverSettings);
            selectorBox.Items.Add(settings.TrackingSettings.AdsbReceiverSettings.NetworkSettings);
            selectorBox.SelectedIndex = 0;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (isDirty)
                {
                    settings.SaveToFile(SettingsFile);
                }
            }
            catch
            {
                MessageBox.Show("Could not save settings file: " + SettingsFile, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isDirty)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }

            this.Close();
        }

        private void selectorBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectorBox.SelectedItem != null)
            {
                grid.SelectedObject = selectorBox.SelectedItem;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void grid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            isDirty = true;
        }


        
    }
}
