namespace BrrrBayBay.ATCSharp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mapGroup = new System.Windows.Forms.GroupBox();
            this.chartInfoGroup = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.zoomLevelBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.longtitudeBox = new System.Windows.Forms.TextBox();
            this.LattitudeBox = new System.Windows.Forms.TextBox();
            this.aircraftGroup = new System.Windows.Forms.GroupBox();
            this.aircraftListView = new System.Windows.Forms.ListView();
            this.callSignHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.altitudeHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groundspeedColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.headingColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.map = new BrrrBayBay.OsmLibrary.MapCanvas();
            this.mapGroup.SuspendLayout();
            this.chartInfoGroup.SuspendLayout();
            this.aircraftGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mapGroup
            // 
            this.mapGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mapGroup.Controls.Add(this.map);
            this.mapGroup.Location = new System.Drawing.Point(3, 3);
            this.mapGroup.Name = "mapGroup";
            this.mapGroup.Size = new System.Drawing.Size(762, 555);
            this.mapGroup.TabIndex = 1;
            this.mapGroup.TabStop = false;
            this.mapGroup.Text = "Chart";
            // 
            // chartInfoGroup
            // 
            this.chartInfoGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartInfoGroup.Controls.Add(this.label3);
            this.chartInfoGroup.Controls.Add(this.zoomLevelBox);
            this.chartInfoGroup.Controls.Add(this.label2);
            this.chartInfoGroup.Controls.Add(this.label1);
            this.chartInfoGroup.Controls.Add(this.longtitudeBox);
            this.chartInfoGroup.Controls.Add(this.LattitudeBox);
            this.chartInfoGroup.Location = new System.Drawing.Point(3, 564);
            this.chartInfoGroup.Name = "chartInfoGroup";
            this.chartInfoGroup.Size = new System.Drawing.Size(762, 49);
            this.chartInfoGroup.TabIndex = 2;
            this.chartInfoGroup.TabStop = false;
            this.chartInfoGroup.Text = "Chart info";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(354, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Zoom level:";
            // 
            // zoomLevelBox
            // 
            this.zoomLevelBox.Location = new System.Drawing.Point(422, 19);
            this.zoomLevelBox.Name = "zoomLevelBox";
            this.zoomLevelBox.ReadOnly = true;
            this.zoomLevelBox.Size = new System.Drawing.Size(37, 20);
            this.zoomLevelBox.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(186, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Lattitude:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Longtitude:";
            // 
            // longtitudeBox
            // 
            this.longtitudeBox.Location = new System.Drawing.Point(74, 19);
            this.longtitudeBox.Name = "longtitudeBox";
            this.longtitudeBox.ReadOnly = true;
            this.longtitudeBox.Size = new System.Drawing.Size(100, 20);
            this.longtitudeBox.TabIndex = 1;
            // 
            // LattitudeBox
            // 
            this.LattitudeBox.Location = new System.Drawing.Point(243, 19);
            this.LattitudeBox.Name = "LattitudeBox";
            this.LattitudeBox.ReadOnly = true;
            this.LattitudeBox.Size = new System.Drawing.Size(100, 20);
            this.LattitudeBox.TabIndex = 0;
            // 
            // aircraftGroup
            // 
            this.aircraftGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.aircraftGroup.Controls.Add(this.aircraftListView);
            this.aircraftGroup.Location = new System.Drawing.Point(3, 3);
            this.aircraftGroup.Name = "aircraftGroup";
            this.aircraftGroup.Size = new System.Drawing.Size(389, 610);
            this.aircraftGroup.TabIndex = 3;
            this.aircraftGroup.TabStop = false;
            this.aircraftGroup.Text = "Aircraft";
            // 
            // aircraftListView
            // 
            this.aircraftListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.aircraftListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.callSignHeader,
            this.altitudeHeader,
            this.groundspeedColumn,
            this.headingColumn});
            this.aircraftListView.FullRowSelect = true;
            this.aircraftListView.GridLines = true;
            this.aircraftListView.HideSelection = false;
            this.aircraftListView.Location = new System.Drawing.Point(6, 19);
            this.aircraftListView.MultiSelect = false;
            this.aircraftListView.Name = "aircraftListView";
            this.aircraftListView.Size = new System.Drawing.Size(377, 585);
            this.aircraftListView.TabIndex = 0;
            this.aircraftListView.UseCompatibleStateImageBehavior = false;
            this.aircraftListView.View = System.Windows.Forms.View.Details;
            // 
            // callSignHeader
            // 
            this.callSignHeader.Text = "Callsign";
            this.callSignHeader.Width = 80;
            // 
            // altitudeHeader
            // 
            this.altitudeHeader.Text = "Altitude";
            this.altitudeHeader.Width = 70;
            // 
            // groundspeedColumn
            // 
            this.groundspeedColumn.Text = "Ground speed";
            this.groundspeedColumn.Width = 90;
            // 
            // headingColumn
            // 
            this.headingColumn.Text = "Heading";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.mapGroup);
            this.splitContainer1.Panel1.Controls.Add(this.chartInfoGroup);
            this.splitContainer1.Panel1MinSize = 480;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.aircraftGroup);
            this.splitContainer1.Panel2MinSize = 370;
            this.splitContainer1.Size = new System.Drawing.Size(1167, 616);
            this.splitContainer1.SplitterDistance = 768;
            this.splitContainer1.TabIndex = 4;
            // 
            // map
            // 
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.map.Location = new System.Drawing.Point(3, 16);
            this.map.Name = "map";
            this.map.Size = new System.Drawing.Size(756, 536);
            this.map.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 616);
            this.Controls.Add(this.splitContainer1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.mapGroup.ResumeLayout(false);
            this.chartInfoGroup.ResumeLayout(false);
            this.chartInfoGroup.PerformLayout();
            this.aircraftGroup.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private BrrrBayBay.OsmLibrary.MapCanvas map;
        private System.Windows.Forms.GroupBox mapGroup;
        private System.Windows.Forms.GroupBox chartInfoGroup;
        private System.Windows.Forms.TextBox LattitudeBox;
        private System.Windows.Forms.TextBox longtitudeBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox zoomLevelBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox aircraftGroup;
        private System.Windows.Forms.ListView aircraftListView;
        private System.Windows.Forms.ColumnHeader callSignHeader;
        private System.Windows.Forms.ColumnHeader altitudeHeader;
        private System.Windows.Forms.ColumnHeader groundspeedColumn;
        private System.Windows.Forms.ColumnHeader headingColumn;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}

