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
            this.plot = new BrrrBayBay.ATCSharp.FlightChartCanvas();
            this.chartInfoGroup = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.zoomLevelBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.centerLongtitudeBox = new System.Windows.Forms.TextBox();
            this.centerLatitudeBox = new System.Windows.Forms.TextBox();
            this.aircraftGroup = new System.Windows.Forms.GroupBox();
            this.aircraftListView = new System.Windows.Forms.ListView();
            this.callSignHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.altitudeHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groundspeedColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.headingColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.mouseModeGroup = new System.Windows.Forms.GroupBox();
            this.mouseDragMapButton = new System.Windows.Forms.RadioButton();
            this.mousePlotCourseButton = new System.Windows.Forms.RadioButton();
            this.courseGroup = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.courseDistanceBox = new System.Windows.Forms.TextBox();
            this.courseBox = new System.Windows.Forms.TextBox();
            this.cursorGroup = new System.Windows.Forms.GroupBox();
            this.cursorLonBox = new System.Windows.Forms.TextBox();
            this.cursorLatBox = new System.Windows.Forms.TextBox();
            this.traceGroup = new System.Windows.Forms.GroupBox();
            this.traceAllCheck = new System.Windows.Forms.CheckBox();
            this.zoomGroup = new System.Windows.Forms.GroupBox();
            this.zoomOutButton = new System.Windows.Forms.Button();
            this.zoomInButton = new System.Windows.Forms.Button();
            this.viewGroup = new System.Windows.Forms.GroupBox();
            this.mapViewButton = new System.Windows.Forms.RadioButton();
            this.radarViewButton = new System.Windows.Forms.RadioButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.systemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mapGroup.SuspendLayout();
            this.chartInfoGroup.SuspendLayout();
            this.aircraftGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.mouseModeGroup.SuspendLayout();
            this.courseGroup.SuspendLayout();
            this.cursorGroup.SuspendLayout();
            this.traceGroup.SuspendLayout();
            this.zoomGroup.SuspendLayout();
            this.viewGroup.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mapGroup
            // 
            this.mapGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mapGroup.Controls.Add(this.plot);
            this.mapGroup.Location = new System.Drawing.Point(116, 3);
            this.mapGroup.Name = "mapGroup";
            this.mapGroup.Size = new System.Drawing.Size(731, 444);
            this.mapGroup.TabIndex = 1;
            this.mapGroup.TabStop = false;
            this.mapGroup.Text = "Chart";
            // 
            // plot
            // 
            this.plot.BackColor = System.Drawing.Color.Black;
            this.plot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plot.DrawAllTraces = true;
            this.plot.DrawScaleBar = true;
            this.plot.Location = new System.Drawing.Point(3, 16);
            this.plot.MapEnabled = true;
            this.plot.MouseDragMode = BrrrBayBay.ATCSharp.ChartMouseModes.MoveMap;
            this.plot.Name = "plot";
            this.plot.RuntimeConfig = null;
            this.plot.Size = new System.Drawing.Size(725, 425);
            this.plot.TabIndex = 0;
            // 
            // chartInfoGroup
            // 
            this.chartInfoGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chartInfoGroup.Controls.Add(this.label3);
            this.chartInfoGroup.Controls.Add(this.zoomLevelBox);
            this.chartInfoGroup.Controls.Add(this.label1);
            this.chartInfoGroup.Controls.Add(this.centerLongtitudeBox);
            this.chartInfoGroup.Controls.Add(this.centerLatitudeBox);
            this.chartInfoGroup.Location = new System.Drawing.Point(116, 450);
            this.chartInfoGroup.Name = "chartInfoGroup";
            this.chartInfoGroup.Size = new System.Drawing.Size(377, 49);
            this.chartInfoGroup.TabIndex = 2;
            this.chartInfoGroup.TabStop = false;
            this.chartInfoGroup.Text = "Plot info";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(278, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Zoom";
            // 
            // zoomLevelBox
            // 
            this.zoomLevelBox.Location = new System.Drawing.Point(318, 19);
            this.zoomLevelBox.Name = "zoomLevelBox";
            this.zoomLevelBox.ReadOnly = true;
            this.zoomLevelBox.Size = new System.Drawing.Size(37, 20);
            this.zoomLevelBox.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Center:";
            // 
            // centerLongtitudeBox
            // 
            this.centerLongtitudeBox.Location = new System.Drawing.Point(161, 19);
            this.centerLongtitudeBox.Name = "centerLongtitudeBox";
            this.centerLongtitudeBox.ReadOnly = true;
            this.centerLongtitudeBox.Size = new System.Drawing.Size(100, 20);
            this.centerLongtitudeBox.TabIndex = 1;
            // 
            // centerLatitudeBox
            // 
            this.centerLatitudeBox.Location = new System.Drawing.Point(55, 19);
            this.centerLatitudeBox.Name = "centerLatitudeBox";
            this.centerLatitudeBox.ReadOnly = true;
            this.centerLatitudeBox.Size = new System.Drawing.Size(100, 20);
            this.centerLatitudeBox.TabIndex = 0;
            // 
            // aircraftGroup
            // 
            this.aircraftGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.aircraftGroup.Controls.Add(this.aircraftListView);
            this.aircraftGroup.Location = new System.Drawing.Point(3, 3);
            this.aircraftGroup.Name = "aircraftGroup";
            this.aircraftGroup.Size = new System.Drawing.Size(382, 502);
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
            this.aircraftListView.HideSelection = false;
            this.aircraftListView.Location = new System.Drawing.Point(6, 19);
            this.aircraftListView.MultiSelect = false;
            this.aircraftListView.Name = "aircraftListView";
            this.aircraftListView.Size = new System.Drawing.Size(370, 477);
            this.aircraftListView.TabIndex = 0;
            this.aircraftListView.UseCompatibleStateImageBehavior = false;
            this.aircraftListView.View = System.Windows.Forms.View.Details;
            this.aircraftListView.SelectedIndexChanged += new System.EventHandler(this.aircraftListView_SelectedIndexChanged);
            // 
            // callSignHeader
            // 
            this.callSignHeader.Text = "Callsign";
            this.callSignHeader.Width = 120;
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
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(0, 27);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.mouseModeGroup);
            this.splitContainer1.Panel1.Controls.Add(this.courseGroup);
            this.splitContainer1.Panel1.Controls.Add(this.cursorGroup);
            this.splitContainer1.Panel1.Controls.Add(this.traceGroup);
            this.splitContainer1.Panel1.Controls.Add(this.zoomGroup);
            this.splitContainer1.Panel1.Controls.Add(this.viewGroup);
            this.splitContainer1.Panel1.Controls.Add(this.mapGroup);
            this.splitContainer1.Panel1.Controls.Add(this.chartInfoGroup);
            this.splitContainer1.Panel1MinSize = 480;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.aircraftGroup);
            this.splitContainer1.Panel2MinSize = 370;
            this.splitContainer1.Size = new System.Drawing.Size(1242, 505);
            this.splitContainer1.SplitterDistance = 850;
            this.splitContainer1.TabIndex = 4;
            // 
            // mouseModeGroup
            // 
            this.mouseModeGroup.Controls.Add(this.mouseDragMapButton);
            this.mouseModeGroup.Controls.Add(this.mousePlotCourseButton);
            this.mouseModeGroup.Location = new System.Drawing.Point(12, 168);
            this.mouseModeGroup.Name = "mouseModeGroup";
            this.mouseModeGroup.Size = new System.Drawing.Size(98, 70);
            this.mouseModeGroup.TabIndex = 8;
            this.mouseModeGroup.TabStop = false;
            this.mouseModeGroup.Text = "Mouse dragging";
            // 
            // mouseDragMapButton
            // 
            this.mouseDragMapButton.AutoSize = true;
            this.mouseDragMapButton.Checked = true;
            this.mouseDragMapButton.Location = new System.Drawing.Point(6, 20);
            this.mouseDragMapButton.Name = "mouseDragMapButton";
            this.mouseDragMapButton.Size = new System.Drawing.Size(75, 17);
            this.mouseDragMapButton.TabIndex = 6;
            this.mouseDragMapButton.TabStop = true;
            this.mouseDragMapButton.Text = "Move map";
            this.mouseDragMapButton.UseVisualStyleBackColor = true;
            this.mouseDragMapButton.CheckedChanged += new System.EventHandler(this.mouseModeButton_CheckedChanged);
            // 
            // mousePlotCourseButton
            // 
            this.mousePlotCourseButton.AutoSize = true;
            this.mousePlotCourseButton.Location = new System.Drawing.Point(6, 43);
            this.mousePlotCourseButton.Name = "mousePlotCourseButton";
            this.mousePlotCourseButton.Size = new System.Drawing.Size(79, 17);
            this.mousePlotCourseButton.TabIndex = 7;
            this.mousePlotCourseButton.Text = "Plot Course";
            this.mousePlotCourseButton.UseVisualStyleBackColor = true;
            this.mousePlotCourseButton.CheckedChanged += new System.EventHandler(this.mouseModeButton_CheckedChanged);
            // 
            // courseGroup
            // 
            this.courseGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.courseGroup.Controls.Add(this.label4);
            this.courseGroup.Controls.Add(this.label2);
            this.courseGroup.Controls.Add(this.courseDistanceBox);
            this.courseGroup.Controls.Add(this.courseBox);
            this.courseGroup.Location = new System.Drawing.Point(667, 450);
            this.courseGroup.Name = "courseGroup";
            this.courseGroup.Size = new System.Drawing.Size(162, 49);
            this.courseGroup.TabIndex = 7;
            this.courseGroup.TabStop = false;
            this.courseGroup.Text = "Course";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(132, 22);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(21, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "km";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "°";
            // 
            // courseDistanceBox
            // 
            this.courseDistanceBox.Location = new System.Drawing.Point(85, 19);
            this.courseDistanceBox.Name = "courseDistanceBox";
            this.courseDistanceBox.ReadOnly = true;
            this.courseDistanceBox.Size = new System.Drawing.Size(44, 20);
            this.courseDistanceBox.TabIndex = 1;
            // 
            // courseBox
            // 
            this.courseBox.Location = new System.Drawing.Point(6, 19);
            this.courseBox.Name = "courseBox";
            this.courseBox.ReadOnly = true;
            this.courseBox.Size = new System.Drawing.Size(51, 20);
            this.courseBox.TabIndex = 0;
            // 
            // cursorGroup
            // 
            this.cursorGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cursorGroup.Controls.Add(this.cursorLonBox);
            this.cursorGroup.Controls.Add(this.cursorLatBox);
            this.cursorGroup.Location = new System.Drawing.Point(499, 450);
            this.cursorGroup.Name = "cursorGroup";
            this.cursorGroup.Size = new System.Drawing.Size(162, 49);
            this.cursorGroup.TabIndex = 6;
            this.cursorGroup.TabStop = false;
            this.cursorGroup.Text = "Cursor";
            // 
            // cursorLonBox
            // 
            this.cursorLonBox.Location = new System.Drawing.Point(82, 19);
            this.cursorLonBox.Name = "cursorLonBox";
            this.cursorLonBox.ReadOnly = true;
            this.cursorLonBox.Size = new System.Drawing.Size(70, 20);
            this.cursorLonBox.TabIndex = 1;
            // 
            // cursorLatBox
            // 
            this.cursorLatBox.Location = new System.Drawing.Point(6, 19);
            this.cursorLatBox.Name = "cursorLatBox";
            this.cursorLatBox.ReadOnly = true;
            this.cursorLatBox.Size = new System.Drawing.Size(70, 20);
            this.cursorLatBox.TabIndex = 0;
            // 
            // traceGroup
            // 
            this.traceGroup.Controls.Add(this.traceAllCheck);
            this.traceGroup.Location = new System.Drawing.Point(12, 244);
            this.traceGroup.Name = "traceGroup";
            this.traceGroup.Size = new System.Drawing.Size(98, 49);
            this.traceGroup.TabIndex = 5;
            this.traceGroup.TabStop = false;
            this.traceGroup.Text = "Trace";
            // 
            // traceAllCheck
            // 
            this.traceAllCheck.AutoSize = true;
            this.traceAllCheck.Location = new System.Drawing.Point(6, 21);
            this.traceAllCheck.Name = "traceAllCheck";
            this.traceAllCheck.Size = new System.Drawing.Size(37, 17);
            this.traceAllCheck.TabIndex = 0;
            this.traceAllCheck.Text = "All";
            this.traceAllCheck.UseVisualStyleBackColor = true;
            this.traceAllCheck.CheckedChanged += new System.EventHandler(this.traceAllCheck_CheckedChanged);
            // 
            // zoomGroup
            // 
            this.zoomGroup.Controls.Add(this.zoomOutButton);
            this.zoomGroup.Controls.Add(this.zoomInButton);
            this.zoomGroup.Location = new System.Drawing.Point(12, 79);
            this.zoomGroup.Name = "zoomGroup";
            this.zoomGroup.Size = new System.Drawing.Size(98, 83);
            this.zoomGroup.TabIndex = 4;
            this.zoomGroup.TabStop = false;
            this.zoomGroup.Text = "Zoom";
            // 
            // zoomOutButton
            // 
            this.zoomOutButton.Location = new System.Drawing.Point(6, 46);
            this.zoomOutButton.Name = "zoomOutButton";
            this.zoomOutButton.Size = new System.Drawing.Size(86, 23);
            this.zoomOutButton.TabIndex = 1;
            this.zoomOutButton.Text = "Zoom out";
            this.zoomOutButton.UseVisualStyleBackColor = true;
            this.zoomOutButton.Click += new System.EventHandler(this.zoomOutButton_Click);
            // 
            // zoomInButton
            // 
            this.zoomInButton.Location = new System.Drawing.Point(6, 17);
            this.zoomInButton.Name = "zoomInButton";
            this.zoomInButton.Size = new System.Drawing.Size(86, 23);
            this.zoomInButton.TabIndex = 0;
            this.zoomInButton.Text = "Zoom in";
            this.zoomInButton.UseVisualStyleBackColor = true;
            this.zoomInButton.Click += new System.EventHandler(this.zoomInButton_Click);
            // 
            // viewGroup
            // 
            this.viewGroup.Controls.Add(this.mapViewButton);
            this.viewGroup.Controls.Add(this.radarViewButton);
            this.viewGroup.Location = new System.Drawing.Point(12, 3);
            this.viewGroup.Name = "viewGroup";
            this.viewGroup.Size = new System.Drawing.Size(98, 70);
            this.viewGroup.TabIndex = 3;
            this.viewGroup.TabStop = false;
            this.viewGroup.Text = "View";
            // 
            // mapViewButton
            // 
            this.mapViewButton.AutoSize = true;
            this.mapViewButton.Location = new System.Drawing.Point(6, 20);
            this.mapViewButton.Name = "mapViewButton";
            this.mapViewButton.Size = new System.Drawing.Size(46, 17);
            this.mapViewButton.TabIndex = 6;
            this.mapViewButton.TabStop = true;
            this.mapViewButton.Text = "Map";
            this.mapViewButton.UseVisualStyleBackColor = true;
            this.mapViewButton.CheckedChanged += new System.EventHandler(this.mapViewButton_CheckedChanged);
            // 
            // radarViewButton
            // 
            this.radarViewButton.AutoSize = true;
            this.radarViewButton.Location = new System.Drawing.Point(6, 43);
            this.radarViewButton.Name = "radarViewButton";
            this.radarViewButton.Size = new System.Drawing.Size(54, 17);
            this.radarViewButton.TabIndex = 7;
            this.radarViewButton.TabStop = true;
            this.radarViewButton.Text = "Radar";
            this.radarViewButton.UseVisualStyleBackColor = true;
            this.radarViewButton.CheckedChanged += new System.EventHandler(this.radarViewButton_CheckedChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1242, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(92, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.systemToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.settingsToolStripMenuItem.Text = "&Settings";
            // 
            // systemToolStripMenuItem
            // 
            this.systemToolStripMenuItem.Name = "systemToolStripMenuItem";
            this.systemToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.systemToolStripMenuItem.Text = "S&ystem";
            this.systemToolStripMenuItem.Click += new System.EventHandler(this.systemToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 533);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.splitContainer1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ATC Sharp";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.mapGroup.ResumeLayout(false);
            this.chartInfoGroup.ResumeLayout(false);
            this.chartInfoGroup.PerformLayout();
            this.aircraftGroup.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.mouseModeGroup.ResumeLayout(false);
            this.mouseModeGroup.PerformLayout();
            this.courseGroup.ResumeLayout(false);
            this.courseGroup.PerformLayout();
            this.cursorGroup.ResumeLayout(false);
            this.cursorGroup.PerformLayout();
            this.traceGroup.ResumeLayout(false);
            this.traceGroup.PerformLayout();
            this.zoomGroup.ResumeLayout(false);
            this.viewGroup.ResumeLayout(false);
            this.viewGroup.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BrrrBayBay.ATCSharp.FlightChartCanvas plot;
        private System.Windows.Forms.GroupBox mapGroup;
        private System.Windows.Forms.GroupBox chartInfoGroup;
        private System.Windows.Forms.TextBox centerLatitudeBox;
        private System.Windows.Forms.TextBox centerLongtitudeBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox zoomLevelBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox aircraftGroup;
        private System.Windows.Forms.ListView aircraftListView;
        private System.Windows.Forms.ColumnHeader callSignHeader;
        private System.Windows.Forms.ColumnHeader altitudeHeader;
        private System.Windows.Forms.ColumnHeader groundspeedColumn;
        private System.Windows.Forms.ColumnHeader headingColumn;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem systemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.GroupBox viewGroup;
        private System.Windows.Forms.RadioButton mapViewButton;
        private System.Windows.Forms.RadioButton radarViewButton;
        private System.Windows.Forms.GroupBox zoomGroup;
        private System.Windows.Forms.Button zoomOutButton;
        private System.Windows.Forms.Button zoomInButton;
        private System.Windows.Forms.GroupBox traceGroup;
        private System.Windows.Forms.CheckBox traceAllCheck;
        private System.Windows.Forms.GroupBox cursorGroup;
        private System.Windows.Forms.TextBox cursorLonBox;
        private System.Windows.Forms.TextBox cursorLatBox;
        private System.Windows.Forms.GroupBox courseGroup;
        private System.Windows.Forms.TextBox courseDistanceBox;
        private System.Windows.Forms.TextBox courseBox;
        private System.Windows.Forms.GroupBox mouseModeGroup;
        private System.Windows.Forms.RadioButton mouseDragMapButton;
        private System.Windows.Forms.RadioButton mousePlotCourseButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
    }
}

