namespace AnalyzeFIT
{
    partial class CalibrateForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBoxIgnoreFirst = new System.Windows.Forms.CheckBox();
            this.checkBoxIgnoreLast = new System.Windows.Forms.CheckBox();
            this.checkBoxIgnoreAfterStop = new System.Windows.Forms.CheckBox();
            this.numericUpDownLapLength = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownCurrentCalibration = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownTolerance = new System.Windows.Forms.NumericUpDown();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Result = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLapLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurrentCalibration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTolerance)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lap Length";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Current Calibration";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tolerance (%)";
            // 
            // checkBoxIgnoreFirst
            // 
            this.checkBoxIgnoreFirst.AutoSize = true;
            this.checkBoxIgnoreFirst.Checked = true;
            this.checkBoxIgnoreFirst.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxIgnoreFirst.Location = new System.Drawing.Point(27, 110);
            this.checkBoxIgnoreFirst.Name = "checkBoxIgnoreFirst";
            this.checkBoxIgnoreFirst.Size = new System.Drawing.Size(78, 17);
            this.checkBoxIgnoreFirst.TabIndex = 3;
            this.checkBoxIgnoreFirst.Text = "Ignore First";
            this.checkBoxIgnoreFirst.UseVisualStyleBackColor = true;
            this.checkBoxIgnoreFirst.CheckedChanged += new System.EventHandler(this.checkBoxIgnoreFirst_CheckedChanged);
            // 
            // checkBoxIgnoreLast
            // 
            this.checkBoxIgnoreLast.AutoSize = true;
            this.checkBoxIgnoreLast.Checked = true;
            this.checkBoxIgnoreLast.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxIgnoreLast.Location = new System.Drawing.Point(27, 141);
            this.checkBoxIgnoreLast.Name = "checkBoxIgnoreLast";
            this.checkBoxIgnoreLast.Size = new System.Drawing.Size(79, 17);
            this.checkBoxIgnoreLast.TabIndex = 4;
            this.checkBoxIgnoreLast.Text = "Ignore Last";
            this.checkBoxIgnoreLast.UseVisualStyleBackColor = true;
            this.checkBoxIgnoreLast.CheckedChanged += new System.EventHandler(this.checkBoxIgnoreLast_CheckedChanged);
            // 
            // checkBoxIgnoreAfterStop
            // 
            this.checkBoxIgnoreAfterStop.AutoSize = true;
            this.checkBoxIgnoreAfterStop.Checked = true;
            this.checkBoxIgnoreAfterStop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxIgnoreAfterStop.Location = new System.Drawing.Point(27, 172);
            this.checkBoxIgnoreAfterStop.Name = "checkBoxIgnoreAfterStop";
            this.checkBoxIgnoreAfterStop.Size = new System.Drawing.Size(106, 17);
            this.checkBoxIgnoreAfterStop.TabIndex = 5;
            this.checkBoxIgnoreAfterStop.Text = "Ignore After Stop";
            this.checkBoxIgnoreAfterStop.UseVisualStyleBackColor = true;
            this.checkBoxIgnoreAfterStop.CheckedChanged += new System.EventHandler(this.checkBoxIgnoreAfterStop_CheckedChanged);
            // 
            // numericUpDownLapLength
            // 
            this.numericUpDownLapLength.DecimalPlaces = 2;
            this.numericUpDownLapLength.Location = new System.Drawing.Point(156, 29);
            this.numericUpDownLapLength.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownLapLength.Name = "numericUpDownLapLength";
            this.numericUpDownLapLength.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownLapLength.TabIndex = 6;
            this.numericUpDownLapLength.Value = new decimal(new int[] {
            40225,
            0,
            0,
            131072});
            this.numericUpDownLapLength.ValueChanged += new System.EventHandler(this.numericUpDownLapLenght_ValueChanged);
            // 
            // numericUpDownCurrentCalibration
            // 
            this.numericUpDownCurrentCalibration.DecimalPlaces = 1;
            this.numericUpDownCurrentCalibration.Location = new System.Drawing.Point(156, 54);
            this.numericUpDownCurrentCalibration.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDownCurrentCalibration.Name = "numericUpDownCurrentCalibration";
            this.numericUpDownCurrentCalibration.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownCurrentCalibration.TabIndex = 7;
            this.numericUpDownCurrentCalibration.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDownCurrentCalibration.ValueChanged += new System.EventHandler(this.numericUpDownCurrentCalibration_ValueChanged);
            // 
            // numericUpDownTolerance
            // 
            this.numericUpDownTolerance.DecimalPlaces = 1;
            this.numericUpDownTolerance.Location = new System.Drawing.Point(156, 76);
            this.numericUpDownTolerance.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDownTolerance.Name = "numericUpDownTolerance";
            this.numericUpDownTolerance.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownTolerance.TabIndex = 8;
            this.numericUpDownTolerance.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownTolerance.ValueChanged += new System.EventHandler(this.numericUpDownTolerance_ValueChanged);
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(308, 12);
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox1.Size = new System.Drawing.Size(345, 511);
            this.listBox1.TabIndex = 9;
            // 
            // Result
            // 
            this.Result.AutoSize = true;
            this.Result.Location = new System.Drawing.Point(27, 218);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(40, 13);
            this.Result.TabIndex = 10;
            this.Result.Text = "Result:";
            // 
            // CalibrateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(665, 528);
            this.Controls.Add(this.Result);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.numericUpDownTolerance);
            this.Controls.Add(this.numericUpDownCurrentCalibration);
            this.Controls.Add(this.numericUpDownLapLength);
            this.Controls.Add(this.checkBoxIgnoreAfterStop);
            this.Controls.Add(this.checkBoxIgnoreLast);
            this.Controls.Add(this.checkBoxIgnoreFirst);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "CalibrateForm";
            this.Text = "CalibrateForm";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLapLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurrentCalibration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTolerance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBoxIgnoreFirst;
        private System.Windows.Forms.CheckBox checkBoxIgnoreLast;
        private System.Windows.Forms.CheckBox checkBoxIgnoreAfterStop;
        private System.Windows.Forms.NumericUpDown numericUpDownLapLength;
        private System.Windows.Forms.NumericUpDown numericUpDownCurrentCalibration;
        private System.Windows.Forms.NumericUpDown numericUpDownTolerance;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label Result;
    }
}