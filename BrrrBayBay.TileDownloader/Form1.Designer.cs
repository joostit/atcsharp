namespace BrrrBayBay.TileDownloader
{
    partial class Form1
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
            this.logBox = new System.Windows.Forms.TextBox();
            this.totalCountLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.downloadCountBox = new System.Windows.Forms.TextBox();
            this.startButton = new System.Windows.Forms.Button();
            this.currentLevelBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.maxLevelLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // logBox
            // 
            this.logBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.logBox.Location = new System.Drawing.Point(12, 84);
            this.logBox.Multiline = true;
            this.logBox.Name = "logBox";
            this.logBox.ReadOnly = true;
            this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logBox.Size = new System.Drawing.Size(385, 288);
            this.logBox.TabIndex = 0;
            // 
            // totalCountLabel
            // 
            this.totalCountLabel.AutoSize = true;
            this.totalCountLabel.Location = new System.Drawing.Point(151, 44);
            this.totalCountLabel.Name = "totalCountLabel";
            this.totalCountLabel.Size = new System.Drawing.Size(10, 13);
            this.totalCountLabel.TabIndex = 1;
            this.totalCountLabel.Text = "-";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tiles:";
            // 
            // downloadCountBox
            // 
            this.downloadCountBox.Location = new System.Drawing.Point(70, 41);
            this.downloadCountBox.Name = "downloadCountBox";
            this.downloadCountBox.ReadOnly = true;
            this.downloadCountBox.Size = new System.Drawing.Size(75, 20);
            this.downloadCountBox.TabIndex = 3;
            this.downloadCountBox.Text = "-";
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(322, 12);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 4;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // currentLevelBox
            // 
            this.currentLevelBox.Location = new System.Drawing.Point(70, 14);
            this.currentLevelBox.Name = "currentLevelBox";
            this.currentLevelBox.ReadOnly = true;
            this.currentLevelBox.Size = new System.Drawing.Size(75, 20);
            this.currentLevelBox.TabIndex = 7;
            this.currentLevelBox.Text = "-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Level:";
            // 
            // maxLevelLabel
            // 
            this.maxLevelLabel.AutoSize = true;
            this.maxLevelLabel.Location = new System.Drawing.Point(151, 17);
            this.maxLevelLabel.Name = "maxLevelLabel";
            this.maxLevelLabel.Size = new System.Drawing.Size(10, 13);
            this.maxLevelLabel.TabIndex = 5;
            this.maxLevelLabel.Text = "-";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 384);
            this.Controls.Add(this.currentLevelBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.maxLevelLabel);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.downloadCountBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.totalCountLabel);
            this.Controls.Add(this.logBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox logBox;
        private System.Windows.Forms.Label totalCountLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox downloadCountBox;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.TextBox currentLevelBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label maxLevelLabel;
    }
}

