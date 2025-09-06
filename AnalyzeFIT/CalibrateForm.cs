using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalyzeFIT
{
    public partial class CalibrateForm : Form
    {
        ProcessFIT aProcessFIT;
        public CalibrateForm(ProcessFIT pf)
        {
            InitializeComponent();
            aProcessFIT = pf;
            Recalculate();
        }

        private void numericUpDownLapLenght_ValueChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void numericUpDownCurrentCalibration_ValueChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void numericUpDownTolerance_ValueChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void checkBoxIgnoreFirst_CheckedChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void checkBoxIgnoreLast_CheckedChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void checkBoxIgnoreAfterStop_CheckedChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void Recalculate()
        {
            double LapLength = (double)numericUpDownLapLength.Value;
            double Tolerance = (double)numericUpDownTolerance.Value;
            double CurrentCalibration = (double)numericUpDownCurrentCalibration.Value;
            bool IgnoreFirst = checkBoxIgnoreFirst.Checked;
            bool IgnoreLast = checkBoxIgnoreLast.Checked;
            bool AfterStop = checkBoxIgnoreAfterStop.Checked;
            double MinLen = LapLength * (1.0 - (Tolerance / 100));
            double MaxLen = LapLength * (1.0 + (Tolerance / 100));
            double StopLen = LapLength * (Tolerance / 100);

            List<double> ValidLaps = new List<double>();
            bool first = true;
            bool skip = false;
            listBox1.BeginUpdate();
            listBox1.Items.Clear();
            int i = 0;
            foreach(double l in aProcessFIT.Laps)
            {
                listBox1.Items.Add(string.Format("Lap {0:0}, {1:0.00}", i+1, l));
                if (first && IgnoreFirst)
                {
                    skip = true;
                }
                first = false;
                if (!skip)
                {
                    if (MinLen < l && l < MaxLen)
                    {
                        ValidLaps.Add(l);
                        listBox1.SetSelected(i, true);
                    }
                }
                skip = (AfterStop && l < StopLen);
                i++;
            }
            if (IgnoreLast && ValidLaps.Count > 0)
                ValidLaps.RemoveAt(ValidLaps.Count - 1);
            listBox1.EndUpdate();
            double Average = ValidLaps.Average();
            double StdDev = Utils.StandardDeviation(ValidLaps, true);
            double StdDevPercent = StdDev / LapLength * 100.0;
            double Ratio = Average / LapLength * 100.0;
            double Calibration = CurrentCalibration / (Ratio/100.0);

            string m = string.Format("Calibration {0:0.00}, Ratio {1:0.00}, StdDev {2:0.00}%, Count{3:0}", Calibration, Ratio, StdDevPercent, ValidLaps.Count);


            Result.Text = m;
        }
    }
}
