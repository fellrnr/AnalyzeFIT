using AnalyzeFITControls;

namespace AnalyzeFIT
{
    partial class AnalyzeFIT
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalyzeFIT));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.recentFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optimizeLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cHIITSmO2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyFitNamesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cHIITSmO2IndependentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.r2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lapsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aOTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calibrateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copySummaryToClipboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.zedGraphControl1 = new ZedGraph.ZedGraphControl();
            this.tableLayoutForDataCheckboxes = new AnalyzeFITControls.DBLayoutPanel(this.components);
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.XAxisComboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.baseSmoothingNumericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.LapCheckBox1 = new System.Windows.Forms.CheckBox();
            this.TRIMPvLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.PowerAtVO2max = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.rRIntervalsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.baseSmoothingNumericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PowerAtVO2max)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.optimizeLayoutToolStripMenuItem,
            this.dataToolStripMenuItem,
            this.copySummaryToClipboardToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1097, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.toolStripSeparator1,
            this.recentFilesToolStripMenuItem,
            this.toolStripSeparator2,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 29);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(235, 34);
            this.openToolStripMenuItem.Text = "Open...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(232, 6);
            // 
            // recentFilesToolStripMenuItem
            // 
            this.recentFilesToolStripMenuItem.Name = "recentFilesToolStripMenuItem";
            this.recentFilesToolStripMenuItem.Size = new System.Drawing.Size(235, 34);
            this.recentFilesToolStripMenuItem.Text = "Recent Files";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(232, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(235, 34);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // optimizeLayoutToolStripMenuItem
            // 
            this.optimizeLayoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cHIITSmO2ToolStripMenuItem,
            this.generalToolStripMenuItem,
            this.copyFitNamesToolStripMenuItem,
            this.cHIITSmO2IndependentToolStripMenuItem});
            this.optimizeLayoutToolStripMenuItem.Name = "optimizeLayoutToolStripMenuItem";
            this.optimizeLayoutToolStripMenuItem.Size = new System.Drawing.Size(158, 29);
            this.optimizeLayoutToolStripMenuItem.Text = "Optimize Layout";
            // 
            // cHIITSmO2ToolStripMenuItem
            // 
            this.cHIITSmO2ToolStripMenuItem.Name = "cHIITSmO2ToolStripMenuItem";
            this.cHIITSmO2ToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.cHIITSmO2ToolStripMenuItem.Text = "CHIIT-SmO2-Shared";
            this.cHIITSmO2ToolStripMenuItem.Click += new System.EventHandler(this.cHIITSmO2ToolStripMenuItem_Click);
            // 
            // generalToolStripMenuItem
            // 
            this.generalToolStripMenuItem.Name = "generalToolStripMenuItem";
            this.generalToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.generalToolStripMenuItem.Text = "General";
            this.generalToolStripMenuItem.Click += new System.EventHandler(this.generalToolStripMenuItem_Click);
            // 
            // copyFitNamesToolStripMenuItem
            // 
            this.copyFitNamesToolStripMenuItem.Name = "copyFitNamesToolStripMenuItem";
            this.copyFitNamesToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.copyFitNamesToolStripMenuItem.Text = "Copy Fit Names";
            this.copyFitNamesToolStripMenuItem.Click += new System.EventHandler(this.copyFitNamesToolStripMenuItem_Click);
            // 
            // cHIITSmO2IndependentToolStripMenuItem
            // 
            this.cHIITSmO2IndependentToolStripMenuItem.Name = "cHIITSmO2IndependentToolStripMenuItem";
            this.cHIITSmO2IndependentToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.cHIITSmO2IndependentToolStripMenuItem.Text = "CHIIT-SmO2-Independent";
            this.cHIITSmO2IndependentToolStripMenuItem.Click += new System.EventHandler(this.cHIITSmO2IndependentToolStripMenuItem_Click);
            // 
            // dataToolStripMenuItem
            // 
            this.dataToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.r2ToolStripMenuItem,
            this.lapsToolStripMenuItem,
            this.aOTToolStripMenuItem,
            this.calibrateToolStripMenuItem,
            this.rRIntervalsToolStripMenuItem});
            this.dataToolStripMenuItem.Name = "dataToolStripMenuItem";
            this.dataToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.dataToolStripMenuItem.Text = "Data";
            // 
            // r2ToolStripMenuItem
            // 
            this.r2ToolStripMenuItem.Name = "r2ToolStripMenuItem";
            this.r2ToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.r2ToolStripMenuItem.Text = "R2";
            this.r2ToolStripMenuItem.Click += new System.EventHandler(this.r2ToolStripMenuItem_Click);
            // 
            // lapsToolStripMenuItem
            // 
            this.lapsToolStripMenuItem.Name = "lapsToolStripMenuItem";
            this.lapsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.lapsToolStripMenuItem.Text = "Laps";
            this.lapsToolStripMenuItem.Click += new System.EventHandler(this.lapsToolStripMenuItem_Click);
            // 
            // aOTToolStripMenuItem
            // 
            this.aOTToolStripMenuItem.Name = "aOTToolStripMenuItem";
            this.aOTToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.aOTToolStripMenuItem.Text = "3AOT";
            this.aOTToolStripMenuItem.Click += new System.EventHandler(this.aOTToolStripMenuItem_Click);
            // 
            // calibrateToolStripMenuItem
            // 
            this.calibrateToolStripMenuItem.Name = "calibrateToolStripMenuItem";
            this.calibrateToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.calibrateToolStripMenuItem.Text = "Calibrate";
            this.calibrateToolStripMenuItem.Click += new System.EventHandler(this.calibrateToolStripMenuItem_Click);
            // 
            // copySummaryToClipboardToolStripMenuItem
            // 
            this.copySummaryToClipboardToolStripMenuItem.Name = "copySummaryToClipboardToolStripMenuItem";
            this.copySummaryToClipboardToolStripMenuItem.Size = new System.Drawing.Size(157, 29);
            this.copySummaryToClipboardToolStripMenuItem.Text = "Display Debug...";
            this.copySummaryToClipboardToolStripMenuItem.Click += new System.EventHandler(this.copySummaryToClipboardToolStripMenuItem_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.ReadOnlyChecked = true;
            this.openFileDialog1.RestoreDirectory = true;
            this.openFileDialog1.Title = "Open FIT file";
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 33);
            this.splitter1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(4, 566);
            this.splitter1.TabIndex = 2;
            this.splitter1.TabStop = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(18, 111);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.zedGraphControl1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutForDataCheckboxes);
            this.splitContainer1.Size = new System.Drawing.Size(1079, 488);
            this.splitContainer1.SplitterDistance = 808;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 3;
            // 
            // zedGraphControl1
            // 
            this.zedGraphControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.zedGraphControl1.IsScrollY2 = true;
            this.zedGraphControl1.IsShowHScrollBar = true;
            this.zedGraphControl1.IsShowPointValues = true;
            this.zedGraphControl1.IsShowVScrollBar = true;
            this.zedGraphControl1.Location = new System.Drawing.Point(0, 0);
            this.zedGraphControl1.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.zedGraphControl1.Name = "zedGraphControl1";
            this.zedGraphControl1.ScrollGrace = 0D;
            this.zedGraphControl1.ScrollMaxX = 0D;
            this.zedGraphControl1.ScrollMaxY = 0D;
            this.zedGraphControl1.ScrollMaxY2 = 0D;
            this.zedGraphControl1.ScrollMinX = 0D;
            this.zedGraphControl1.ScrollMinY = 0D;
            this.zedGraphControl1.ScrollMinY2 = 0D;
            this.zedGraphControl1.Size = new System.Drawing.Size(400, 200);
            this.zedGraphControl1.TabIndex = 0;
            this.zedGraphControl1.UseExtendedPrintDialog = true;
            this.zedGraphControl1.MouseLeave += new System.EventHandler(this.zedGraphControl1_MouseLeave);
            this.zedGraphControl1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.zedGraphControl1_MouseMove);
            // 
            // tableLayoutForDataCheckboxes
            // 
            this.tableLayoutForDataCheckboxes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutForDataCheckboxes.AutoSize = true;
            this.tableLayoutForDataCheckboxes.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutForDataCheckboxes.ColumnCount = 1;
            this.tableLayoutForDataCheckboxes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutForDataCheckboxes.Location = new System.Drawing.Point(4, 5);
            this.tableLayoutForDataCheckboxes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutForDataCheckboxes.Name = "tableLayoutForDataCheckboxes";
            this.tableLayoutForDataCheckboxes.RowCount = 1;
            this.tableLayoutForDataCheckboxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutForDataCheckboxes.Size = new System.Drawing.Size(251, 484);
            this.tableLayoutForDataCheckboxes.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.label1);
            this.flowLayoutPanel1.Controls.Add(this.XAxisComboBox1);
            this.flowLayoutPanel1.Controls.Add(this.label2);
            this.flowLayoutPanel1.Controls.Add(this.baseSmoothingNumericUpDown1);
            this.flowLayoutPanel1.Controls.Add(this.LapCheckBox1);
            this.flowLayoutPanel1.Controls.Add(this.TRIMPvLabel);
            this.flowLayoutPanel1.Controls.Add(this.label3);
            this.flowLayoutPanel1.Controls.Add(this.PowerAtVO2max);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(20, 43);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1077, 58);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label1.Size = new System.Drawing.Size(52, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "X-axis";
            // 
            // XAxisComboBox1
            // 
            this.XAxisComboBox1.FormattingEnabled = true;
            this.XAxisComboBox1.Items.AddRange(new object[] {
            "Clock Time",
            "Elapsed Time",
            "Time Ignoring Pauses",
            "Distance"});
            this.XAxisComboBox1.Location = new System.Drawing.Point(64, 5);
            this.XAxisComboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.XAxisComboBox1.Name = "XAxisComboBox1";
            this.XAxisComboBox1.Size = new System.Drawing.Size(301, 28);
            this.XAxisComboBox1.TabIndex = 0;
            this.XAxisComboBox1.Text = "Clock Time";
            this.XAxisComboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(373, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label2.Size = new System.Drawing.Size(127, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Base Smoothing";
            // 
            // baseSmoothingNumericUpDown1
            // 
            this.baseSmoothingNumericUpDown1.DecimalPlaces = 1;
            this.baseSmoothingNumericUpDown1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.baseSmoothingNumericUpDown1.Location = new System.Drawing.Point(508, 5);
            this.baseSmoothingNumericUpDown1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.baseSmoothingNumericUpDown1.Name = "baseSmoothingNumericUpDown1";
            this.baseSmoothingNumericUpDown1.Size = new System.Drawing.Size(80, 26);
            this.baseSmoothingNumericUpDown1.TabIndex = 3;
            this.baseSmoothingNumericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // LapCheckBox1
            // 
            this.LapCheckBox1.AutoSize = true;
            this.LapCheckBox1.Location = new System.Drawing.Point(596, 5);
            this.LapCheckBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.LapCheckBox1.Name = "LapCheckBox1";
            this.LapCheckBox1.Size = new System.Drawing.Size(70, 24);
            this.LapCheckBox1.TabIndex = 4;
            this.LapCheckBox1.Text = "Laps";
            this.LapCheckBox1.UseVisualStyleBackColor = true;
            this.LapCheckBox1.CheckedChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // TRIMPvLabel
            // 
            this.TRIMPvLabel.AutoSize = true;
            this.TRIMPvLabel.Location = new System.Drawing.Point(674, 8);
            this.TRIMPvLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.TRIMPvLabel.Name = "TRIMPvLabel";
            this.TRIMPvLabel.Size = new System.Drawing.Size(82, 20);
            this.TRIMPvLabel.TabIndex = 5;
            this.TRIMPvLabel.Text = "TRIMPv: 0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(764, 8);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Watts at VO2max";
            // 
            // PowerAtVO2max
            // 
            this.PowerAtVO2max.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.PowerAtVO2max.Location = new System.Drawing.Point(906, 5);
            this.PowerAtVO2max.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PowerAtVO2max.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.PowerAtVO2max.Name = "PowerAtVO2max";
            this.PowerAtVO2max.Size = new System.Drawing.Size(100, 26);
            this.PowerAtVO2max.TabIndex = 7;
            this.PowerAtVO2max.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.PowerAtVO2max.ValueChanged += new System.EventHandler(this.WattsAtVO2max_ValueChanged);
            // 
            // rRIntervalsToolStripMenuItem
            // 
            this.rRIntervalsToolStripMenuItem.Name = "rRIntervalsToolStripMenuItem";
            this.rRIntervalsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.rRIntervalsToolStripMenuItem.Text = "RR Intervals";
            this.rRIntervalsToolStripMenuItem.Click += new System.EventHandler(this.rRIntervalsToolStripMenuItem_Click);
            // 
            // AnalyzeFIT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1097, 599);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AnalyzeFIT";
            this.Text = "Fellrnr\'s Analyze FIT";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnalyzeFIT_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AnalyzeFIT_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.baseSmoothingNumericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PowerAtVO2max)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private ZedGraph.ZedGraphControl zedGraphControl1;
        private DBLayoutPanel tableLayoutForDataCheckboxes;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox XAxisComboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown baseSmoothingNumericUpDown1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem recentFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.CheckBox LapCheckBox1;
        private System.Windows.Forms.ToolStripMenuItem optimizeLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cHIITSmO2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyFitNamesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cHIITSmO2IndependentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem r2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lapsToolStripMenuItem;
        private System.Windows.Forms.Label TRIMPvLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown PowerAtVO2max;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStripMenuItem aOTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calibrateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copySummaryToClipboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rRIntervalsToolStripMenuItem;
    }
}

