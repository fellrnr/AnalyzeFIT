using Dynastream.Fit;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ZedGraph;

namespace AnalyzeFIT
{
    public partial class AnalyzeFIT : Form
    {
        AnalyzerModel anAnalyzerModel;

        protected MruStripMenu mruMenu;
        static string mruRegKey = "SOFTWARE\\Fellrnr\\AnalyzeFIT";

        protected string curFileName;
        ProcessFIT lastProcessFit = null;

        public AnalyzeFIT(string[] args)
        {
            //MessageBox.Show("Got here with " + args[0]);
            try
            {
                InitializeComponent();
                WindowState = FormWindowState.Maximized;

                mruMenu = new MruStripMenuInline(fileToolStripMenuItem, recentFilesToolStripMenuItem, new MruStripMenu.ClickedHandler(OnMruFile), mruRegKey + "\\MRU", 16);

                zedGraphControl1.GraphPane.BaseDimension = 30f; //smaller is bigger font

                anAnalyzerModel = new AnalyzerModel(tableLayoutForDataCheckboxes, zedGraphControl1, XAxisComboBox1, baseSmoothingNumericUpDown1, LapCheckBox1, PowerAtVO2max, toolTip1);
                //try
                //{
                if (args.Length != 0)
                {
                    //ProcessFIT aProcessFIT = new ProcessFIT(args[0]);
                    //anAnalyzerModel.AddFit(aProcessFIT);

                    //anAnalyzerModel.RefreshGraphs();
                    foreach (string s in args)
                        ProcessFile(s);
                }
            }
            catch(Exception ex) { MessageBox.Show("Oops: " + ex);  }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnMruFile(int number, String filename)
        {
            OpenFile(filename);

            mruMenu.SetFirstFile(number);
        }



        private void ProcessFile(string file)
        {
            ProcessFIT aProcessFIT = new ProcessFIT(file, (double)PowerAtVO2max.Value);
            //MessageBox.Show(aProcessFIT.GetSummary());
            anAnalyzerModel.AddFit(aProcessFIT);

            lastProcessFit = aProcessFIT;
            UpdateTRIMPv();

            anAnalyzerModel.RefreshGraphs();
        }

        List<ProcessFIT> fits = new List<ProcessFIT>();
        List<Dictionary<string, CheckBox>> Checkboxes = new List<Dictionary<string, CheckBox>>();

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                OpenFile(openFileDialog1.FileName);
            }
        }

        private void OpenFile(string FileName)
        {
            mruMenu.AddFile(openFileDialog1.FileName);
            ProcessFile(FileName);
            /*
            ProcessFIT aProcessFIT = new ProcessFIT(FileName, (double)PowerAtVO2max.Value);
            //MessageBox.Show(aProcessFIT.GetSummary());
            anAnalyzerModel.AddFit(aProcessFIT);

            anAnalyzerModel.RefreshGraphs();
            */
        }



        //crosshairs
        private double? CrossHairX = null;
        private double? CrossHairY = null;
        LineObj xHairOld = new LineObj();
        LineObj yHairOld = new LineObj();
        private void zedGraphControl1_MouseMove(object sender, MouseEventArgs e)
        {
            ZedGraph.ZedGraphControl ZedGraph = zedGraphControl1;//hack

            double x, y;
            ZedGraph.GraphPane.ReverseTransform(e.Location, out x, out y);


            if (x < ZedGraph.GraphPane.XAxis.Scale.Min ||
                x > ZedGraph.GraphPane.XAxis.Scale.Max ||
                y < ZedGraph.GraphPane.YAxis.Scale.Min ||
                y > ZedGraph.GraphPane.YAxis.Scale.Max
                )//out of the bounds
            {
                zedGraphControl1_MouseLeave(new object(), new EventArgs());
            }
            else//ok draw
            {

                if (CrossHairX != null && CrossHairY != null)
                {
                    ZedGraph.GraphPane.GraphObjList.Remove(xHairOld);
                    ZedGraph.GraphPane.GraphObjList.Remove(yHairOld);
                }

                LineObj xHair = new LineObj(ZedGraph.GraphPane.XAxis.Scale.Min, y, ZedGraph.GraphPane.XAxis.Scale.Max, y);
                LineObj yHair = new LineObj(x, ZedGraph.GraphPane.YAxis.Scale.Min, x, ZedGraph.GraphPane.YAxis.Scale.Max);

                ZedGraph.GraphPane.GraphObjList.Add(xHair);
                xHairOld = xHair;

                ZedGraph.GraphPane.GraphObjList.Add(yHair);
                yHairOld = yHair;

                CrossHairY = y;
                CrossHairX = x;


                ZedGraph.Refresh();
            }

        }

        private void zedGraphControl1_MouseLeave(object sender, EventArgs e)
        {
            if (CrossHairX != null && CrossHairY != null)
            {
                ZedGraph.ZedGraphControl ZedGraph = zedGraphControl1;//hack
                ZedGraph.GraphPane.GraphObjList.Remove(xHairOld);
                ZedGraph.GraphPane.GraphObjList.Remove(yHairOld);
                ZedGraph.Refresh();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            anAnalyzerModel.RefreshGraphs();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            anAnalyzerModel.RefreshGraphs();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mruMenu.SaveToRegistry();
            Application.Exit();
        }


        private void AnalyzeFIT_FormClosing(object sender, FormClosingEventArgs e)
        {
            mruMenu.SaveToRegistry();

        }

        private void AnalyzeFIT_FormClosed(object sender, FormClosedEventArgs e)
        {
            mruMenu.SaveToRegistry();
        }

        private void cHIITSmO2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anAnalyzerModel.OptimiszeSmO2Shared();
        }

        private void generalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anAnalyzerModel.OptimiszeGeneral();
        }

        private void copyFitNamesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anAnalyzerModel.CopyFitNames();
        }

        private void cHIITSmO2IndependentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anAnalyzerModel.OptimiszeSmO2Independent();

        }

        private void r2ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void lapsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ProcessFIT pf in fits)
            {
                string msg = pf.LapMessage;
                Clipboard.SetText(msg);
                BigDialog bd = new BigDialog(msg);
                bd.Show();
            }

        }

        private void WattsAtVO2max_ValueChanged(object sender, EventArgs e)
        {
            UpdateTRIMPv();
        }

        private void UpdateTRIMPv()
        {
            if (lastProcessFit != null)
            {
                lastProcessFit.PowerAtVO2max = (double)PowerAtVO2max.Value;
                lastProcessFit.EnrichTRIMPv();
                anAnalyzerModel.RefreshGraphs();
            }
            TRIMPvLabel.Text = lastProcessFit.TRIMPv;
        }


        //3AOT analysis
        private void aOTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(lastProcessFit == null)
            {
                MessageBox.Show("Sorry, no FIT");
                return;
            }

        }

        private void calibrateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lastProcessFit == null)
            {
                MessageBox.Show("Sorry, no FIT");
                return;
            }
            CalibrateForm aCalibrateForm = new CalibrateForm(lastProcessFit);
            aCalibrateForm.Show();

        }

        private void copySummaryToClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(lastProcessFit != null)
            {
                string msg = lastProcessFit.GetSummary();
                Clipboard.SetText(msg);
                BigDialog bd = new BigDialog(msg);
                bd.Show();
            }

        }

        private void rRIntervalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (lastProcessFit != null)
            {
                sb.AppendLine("RR Intervals (ms):");

                int count40 = 0;
                int count50 = 0;
                int count60 = 0;
                int count70 = 0;
                double sum = 0;
                const int windowSize = 30;
                double[] RRIntervals = lastProcessFit.RRIntervalMsec.ToArray();
                for (int i = 0; i < RRIntervals.Length; i++)
                {
                    double rr = RRIntervals[i];
                    sum += rr;
                    //wait until we have enough samples
                    if (i > windowSize)
                    {
                        double rrOld = RRIntervals[i - windowSize];
                        sum -= rrOld;
                        double avg = sum / windowSize;
                        //anything 40% away from the average is an arrhythmia
                        if (Math.Abs(rr - avg) > 0.4 * avg)
                            count40++;
                        if (Math.Abs(rr - avg) > 0.5 * avg)
                            count50++;
                        if (Math.Abs(rr - avg) > 0.6 * avg)
                            count60++;
                        if (Math.Abs(rr - avg) > 0.7 * avg)
                            count70++;

                    }
                }

                sb.AppendLine($"PVCs 40%: {count40}, {count40 * 100.0 / RRIntervals.Length:0.000}%");
                sb.AppendLine($"PVCs 50%: {count50}, {count50 * 100.0 / RRIntervals.Length:0.000}%");
                sb.AppendLine($"PVCs 60%: {count60}, {count60 * 100.0 / RRIntervals.Length:0.000}%");
                sb.AppendLine($"PVCs 70%: {count70}, {count70 * 100.0 / RRIntervals.Length:0.000}%");
                sum = 0;
                for (int i = 0; i < RRIntervals.Length; i++)
                {
                    double rr = RRIntervals[i];
                    sum += rr;
                    //wait until we have enough samples
                    string alert = "";
                    if (i > windowSize)
                    {
                        double rrOld = RRIntervals[i - windowSize];
                        sum -= rrOld;
                        double avg = sum / windowSize;
                        //anything 40% away from the average is an arrhythmia
                        if (Math.Abs(rr - avg) > 0.4 * avg)
                            alert += "*";
                        if (Math.Abs(rr - avg) > 0.5 * avg)
                            alert += "*";
                        if (Math.Abs(rr - avg) > 0.6 * avg)
                            alert += "*";
                        if (Math.Abs(rr - avg) > 0.7 * avg)
                            alert += "*";

                    }
                    double hr = 60.0 / rr * 1000.0;
                    sb.AppendLine($"{rr:0} ({hr:0.0}) {alert}");
                }

                Clipboard.SetText(sb.ToString());
                BigDialog bd = new BigDialog(sb.ToString());
                bd.Show();
            }
        }
    }
}