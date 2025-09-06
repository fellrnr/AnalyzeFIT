using System.Windows.Forms;
//using NPlot;
//using System.Windows.Forms.DataVisualization.Charting;
using ZedGraph;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;

namespace AnalyzeFIT
{
    public class AnalyzerModel
    {
        TableLayoutPanel tableLayoutPanel1;
        ZedGraphControl zedGraphControl1;
        CheckBox LapCheckBox;
        //Dictionary<string, int> ShowCheckBoxRows = new Dictionary<string, int>();
        //Dictionary<string, int> SmoothCheckBoxRows = new Dictionary<string, int>();
        Dictionary<string, ProcessFIT> fits = new Dictionary<string, ProcessFIT>();

        NumericUpDown baseSmoothingNumericUpDown1;
        ComboBox XAxisComboBox1;
        FitControls aFitControls;
        public AnalyzerModel(TableLayoutPanel tableLayoutPanel1, ZedGraphControl zedGraphControl1, ComboBox XAxisComboBox1, NumericUpDown baseSmoothingNumericUpDown1, CheckBox LapCheckBox)
        {
            this.tableLayoutPanel1 = tableLayoutPanel1;
            this.zedGraphControl1 = zedGraphControl1;
            this.XAxisComboBox1 = XAxisComboBox1;
            this.baseSmoothingNumericUpDown1 = baseSmoothingNumericUpDown1;
            this.LapCheckBox = LapCheckBox;
            aFitControls = new FitControls(tableLayoutPanel1, this);
        }

        Stopwatch Sub_AddFit = new Stopwatch();

        public void AddFit(ProcessFIT aProcessFIT)
        {
            if (fits.ContainsKey(aProcessFIT.file))
            {
                MessageBox.Show("Sorry, file already added");
                return;
            }
            Sub_AddFit.Start();
            tableLayoutPanel1.SuspendLayout();

            fits.Add(aProcessFIT.file, aProcessFIT);


            const int controlsperfile = 8;
            int column = controlsperfile * (fits.Count - 1);
            aFitControls.AddFit(aProcessFIT, column);

            Button aButton = new Button();
            aButton.Text = aProcessFIT.file;
            aButton.AutoSize = true;
            aButton.Click += new System.EventHandler(this.fileButton_Click);
            tableLayoutPanel1.Controls.Add(aButton, column, 0);

            AddLabel(column + 1, "Smooth");
            AddLabel(column + 2, "Fill");
            AddLabel(column + 3, "Thickness");
            AddLabel(column + 4, "Ignore\r\nZeros");
            AddLabel(column + 5, "Layer");
            AddLabel(column + 6, "Axis #");

            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnCount++;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            foreach (KeyValuePair<string, List<double?>> kvp in aProcessFIT.data)
            {

                if (!XAxisComboBox1.Items.Contains(kvp.Key))
                    XAxisComboBox1.Items.Add(kvp.Key);
            }
            tableLayoutPanel1.ResumeLayout();
            Sub_AddFit.Stop();
        }

        private void AddLabel(int column, string text)
        {
            System.Windows.Forms.Label filllabel = new System.Windows.Forms.Label();
            filllabel.Text = text;
            filllabel.AutoSize = true;
            tableLayoutPanel1.Controls.Add(filllabel, column, 0);
        }


        private void AddLaps(ProcessFIT aProcessFIT)
        {

            if (aProcessFIT.LapTimes == null || aProcessFIT.LapTimes.Count == 0)
                return;

            string xtype = XAxisComboBox1.Text;
            foreach (DateTime lap in aProcessFIT.LapTimes)
            {
                double? xval = 0;
                if (xtype.ToLower().Contains("clock"))
                {
                    xval = new XDate(lap);  //new XDate(kvp2.Key);
                }
                else if (xtype.ToLower().Contains("elapsed"))
                {
                    double now = new XDate(lap);
                    double then = new XDate(aProcessFIT.StartTime);  //new XDate(kvp2.Key);
                    xval = (now - then);// * 60 * 60 * 24; //days to seconds
                }
                else
                {
                    return; //give up
                }
                if (xval != null)
                {
                    double x = (double)xval;
                    LineItem line = new LineItem(String.Empty, new[] { x, x },
                                    new[] { zedGraphControl1.GraphPane.YAxis.Scale.Min, zedGraphControl1.GraphPane.YAxis.Scale.Max },
                                    Color.DarkRed, SymbolType.None);
                    //line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                    line.Line.Width = 1f;

                    zedGraphControl1.GraphPane.CurveList.Add(line);
                }
            }

        }

 
        Stopwatch Sub_RefreshGraphs = new Stopwatch();
        public void RefreshGraphs()
        {
            Sub_RefreshGraphs.Start();
            GraphPane myPane = zedGraphControl1.GraphPane;

            myPane.CurveList.Clear();
            myPane.Y2AxisList.Clear();
            AxisLookup.Clear();

            string xtype = XAxisComboBox1.Text;

            // Set the titles and axis labels
            myPane.Title.Text = "Fellrnr's Analyze FIT File";
            //myPane.XAxis.Title = "Time";
            //myPane.YAxis.Title = "Velocity, m/s";
            //myPane.XAxis.Type = AxisType.Date;
            bool isCurve = true;
            if (xtype.ToLower().Contains("clock"))
            {
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Title.Text = "Clock (HH:MM:SS)";
                myPane.XAxis.Scale.Format = "HH:mm:ss";
                myPane.XAxis.Scale.MajorUnit = DateUnit.Minute;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Minute;
            }
            else if (xtype.ToLower().Contains("elapsed"))
            {
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Title.Text = "Elapsed (HH:MM:SS)";
                myPane.XAxis.Scale.Format = "HH:mm:ss";
                myPane.XAxis.Scale.MajorUnit = DateUnit.Minute;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Minute;
            }
            else if (xtype.ToLower().Contains("distance"))
            {
                myPane.XAxis.Type = AxisType.Linear;
                myPane.XAxis.Title.Text = "Distance (Km)";
                myPane.XAxis.Scale.Format = "n";
            }
            else
            {
                isCurve = false;
                myPane.XAxis.Type = AxisType.Linear;
                myPane.XAxis.Title.Text = xtype;
                myPane.XAxis.Scale.Format = "n";
            }
            //myPane.XAxis.Scale.Min = DateTime.Now.Subtract(new TimeSpan(0, 0, 10, 0, 0).ToOADate();
            //myPane.XAxis.Scale.Max = DateTime.Now.ToOADate();


            zedGraphControl1.AxisChange();
            zedGraphControl1.Invalidate();
            zedGraphControl1.Refresh();

            myPane.YAxis.IsVisible = false;
            myPane.YAxis.MajorGrid.IsZeroLine = false;
            System.DateTime? start = null;
            System.DateTime? end = null;
            int i = 0;
            int f = 0;
            double xmin = double.MaxValue;
            double xmax = double.MinValue;
            foreach (KeyValuePair<string, ProcessFIT> kvp3 in fits)
            {
                ProcessFIT aProcessFIT = kvp3.Value;
                //Dictionary<string, CheckBox> cbs = Checkboxes[f];
                //Dictionary<string, NumericUpDown> nuds = Smoothers[f];
                //Dictionary<string, CheckBox> fbs = Fillers[f];
                //Dictionary<string, NumericUpDown> tuds = Thickness[f];
                //Dictionary<string, CheckBox> zbs = IgnoreZero[f];
                f++;

                System.DateTime first = aProcessFIT.TimeStamps[0];
                System.DateTime last = aProcessFIT.TimeStamps[aProcessFIT.TimeStamps.Count - 1];
                if (start == null || first < start)
                    start = first;
                if (end == null || last > end)
                    end = last;
                //foreach (KeyValuePair<string, Dictionary<System.DateTime, double>> kvp in aProcessFIT.data)
                string fitname = kvp3.Key;

                foreach (KeyValuePair<string, List<double?>> kvp in aProcessFIT.data)
                {
                    string fieldname = kvp.Key;
                    if (aFitControls.isCheckedForShown(fitname, fieldname)) //cbs[kvp.Key].Checked)
                    {
                        PointPairList theXYValuePairs = new PointPairList();
                        //double min = double.MaxValue;
                        //double max = double.MinValue;

                        //Dictionary<System.DateTime, double> data = kvp.Value;
                        List<double?> data = kvp.Value;
                        Utils.Smooth(ref data, (double)(aFitControls.ValueForSmoothers(fitname, fieldname) + baseSmoothingNumericUpDown1.Value));//(nuds[kvp.Key].Value + baseSmoothingNumericUpDown1.Value));



                        //foreach (KeyValuePair<System.DateTime, double> kvp2 in data)
                        //for (int field = 0; field < aProcessFIT.TimeStamps.Count; field++)
                        //foreach(double? value in data)
                        for (int record = 0; record < data.Count; record++)
                        {
                            if (data[record] != null && (!aFitControls.isCheckedForIgnoreZero(fitname, fieldname) || data[record] != 0.0))
                            {
                                double? xval = 0;
                                if (xtype.ToLower().Contains("clock"))
                                {
                                    xval = new XDate(aProcessFIT.TimeStamps[record]);  //new XDate(kvp2.Key);
                                }
                                else if (xtype.ToLower().Contains("elapsed"))
                                {
                                    double now = new XDate(aProcessFIT.TimeStamps[record]);
                                    double then = new XDate(aProcessFIT.StartTime);  //new XDate(kvp2.Key);
                                    xval = (now - then);// * 60 * 60 * 24; //days to seconds
                                }
                                else if (xtype.ToLower().Contains("distance"))
                                {
                                    xval = aProcessFIT.DistanceMeters[record] / 1000;
                                }
                                else
                                {
                                    xval = aProcessFIT.data[xtype][record];
                                }
                                if (xval != null && (!aFitControls.isCheckedForIgnoreZero(fitname, fieldname) || xval != 0.0))
                                {
                                    theXYValuePairs.Add((double)xval, (double)data[record]);
                                    xmin = Math.Min(xmin, (double)xval);
                                    xmax = Math.Max(xmax, (double)xval);
                                }
                            }
                        }
                        Coloring aColoring = GetColor(i);
                        aFitControls.setShownColor(fitname, fieldname, aColoring.color);
                        LineItem myCurve;
                        LineItem regressionCurve = null;
                        if (isCurve)
                        {
                            myCurve = myPane.AddCurve(kvp.Key, theXYValuePairs, aColoring.color, SymbolType.None);
                            myCurve.Line.Width = aColoring.thickness + (float)aFitControls.ValueForThickness(fitname, fieldname); // tuds[kvp.Key].Value;
                            myCurve.Symbol.Fill = new Fill(Color.White);
                            if (aFitControls.isCheckedForFillers(fitname, fieldname))
                                myCurve.Line.Fill = new Fill(aColoring.fill);
                        }
                        else
                        {
                            double rsquared, yintercept, slope;
                            Utils.LinearRegression(theXYValuePairs,
                                 out rsquared, out yintercept,
                                 out slope);


                            myCurve = myPane.AddCurve(kvp.Key, theXYValuePairs, aColoring.color, SymbolType.Default);
                            //myCurve.Line.Width = aColoring.thickness;
                            myCurve.Line.IsVisible = false;
                            //myCurve.Symbol.Fill = new Fill(Color.White);

                            string title = String.Format("{0} r2:{1:#.####}", kvp.Key, rsquared);
                            PointPairList regressionList = theXYValuePairs.LinearRegression(theXYValuePairs, theXYValuePairs.Count, xmin, xmax);
                            regressionCurve = myPane.AddCurve(title, regressionList, aColoring.color, SymbolType.None);
                            myCurve.Line.Width = aColoring.thickness + (float)aFitControls.ValueForThickness(fitname, fieldname); // //tuds[kvp.Key].Value;
                            myCurve.Symbol.Fill = new Fill(Color.White);

                        }

                        myCurve.IsY2Axis = true;
                        // Associate this curve with the second Y2 axis

                        SetupAxis(myPane, aProcessFIT, fitname, fieldname, aColoring, i, myCurve, regressionCurve);
                        i++;
                    }
                }
            }

            //myPane.XAxis.Scale.Min = ((System.DateTime)start).ToOADate();
            //myPane.XAxis.Scale.Max = ((System.DateTime)end).ToOADate();
            myPane.XAxis.Scale.Min = xmin;
            myPane.XAxis.Scale.Max = xmax;
            foreach (LineItem li in FixLayerSepList)
            {
                li.Points[0].X = xmin;
                li.Points[1].X = xmax;
            }
            myPane.XAxis.Scale.MagAuto = false;


            //if(i > 1)
            zedGraphControl1.AxisChange();
            foreach (KeyValuePair<string, ProcessFIT> kvp3 in fits)
            {
                ProcessFIT aProcessFIT = kvp3.Value;
                if (LapCheckBox.Checked)
                    AddLaps(aProcessFIT);
            }
            zedGraphControl1.Invalidate();
            zedGraphControl1.Refresh();
            Sub_RefreshGraphs.Stop();
        }


        Dictionary<int, MyAxis> AxisLookup = new Dictionary<int, MyAxis>();
        private void SetupAxis(GraphPane myPane, ProcessFIT aProcessFIT, string fitname, string fieldname, Coloring aColoring, int i, LineItem myCurve, LineItem regressionCurve)
        {
            int axisnumber = aFitControls.ValueForAxisNumber(fitname, fieldname);
            if (axisnumber > 0 && AxisLookup.ContainsKey(axisnumber))
            {
                MyAxis myAxis = AxisLookup[axisnumber];

                myCurve.YAxisIndex = myAxis.axisoffset;
                if (regressionCurve != null)
                {
                    regressionCurve.IsY2Axis = true;
                    regressionCurve.YAxisIndex = myAxis.axisoffset;
                }

                if (!myAxis.yAxis.Title.Text.Contains(fieldname))
                {
                    myAxis.yAxis.Title.Text = myAxis.yAxis.Title.Text + " / " + fieldname;
                }
                SetMinMax(myAxis, fitname, fieldname, aProcessFIT);
            }
            else
            {
                myCurve.YAxisIndex = i;
                if (regressionCurve != null)
                {
                    regressionCurve.IsY2Axis = true;
                    regressionCurve.YAxisIndex = i;
                }

                Y2Axis yAxis = new Y2Axis(fieldname);
                yAxis.IsVisible = true;
                yAxis.MajorGrid.IsZeroLine = false;
                yAxis.MajorTic.IsInside = false;
                yAxis.MinorTic.IsInside = false;
                yAxis.Scale.FontSpec.FontColor = aColoring.color;
                yAxis.Title.FontSpec.FontColor = aColoring.color;
                yAxis.MajorTic.IsOpposite = false;
                yAxis.MinorTic.IsOpposite = false;
                yAxis.Scale.Align = AlignP.Inside;
                yAxis.Type = AxisType.Linear;
                myPane.Y2AxisList.Add(yAxis);
                MyAxis myAxis = new MyAxis();
                myAxis.yAxis = yAxis;
                myAxis.axisoffset = i;
                SetMinMax(myAxis, fitname, fieldname, aProcessFIT);
                if (axisnumber > 0)
                    AxisLookup.Add(axisnumber, myAxis);
            }
        }

        private class MyAxis
        {
            public Y2Axis yAxis;
            public int axisoffset;
            public double min = double.MaxValue;
            public double max = double.MinValue;
        }

        private void SetMinMax(MyAxis anAxis, string fitname, string fieldname, ProcessFIT aProcessFIT)
        {
            double omin = aFitControls.isCheckedForIgnoreZero(fitname, fieldname) ? aProcessFIT.minimumsIgnoreZero[fieldname] : aProcessFIT.minimums[fieldname];
            double omax = aProcessFIT.maximums[fieldname];
            double odelta = omax - omin;
            double grace = 0.1;
            double min = omin - odelta * grace;
            double max = omax + odelta * grace;
            double delta = max - min;

            min = Math.Min(anAxis.min, min);
            max = Math.Max(anAxis.max, max);
            anAxis.max = max;
            anAxis.min = min;
            
            int layer = aFitControls.ValueForLayer(fitname, fieldname);
            if (layer > 0)
            {
                int MaxLayer = aFitControls.MaxLayer();
                int LayerZeroOffset = layer - 1;
                double minscaled = min + (delta * ((MaxLayer - LayerZeroOffset) - MaxLayer));
                double maxscaled = max + (delta * (MaxLayer - LayerZeroOffset - 1));
                anAxis.yAxis.Scale.Min = minscaled;// * 0.999;
                anAxis.yAxis.Scale.Max = maxscaled;// * 1.001;

                //anAxis.yAxis.Scale.MinGrace = 0.1;
                //anAxis.yAxis.Scale.MaxGrace = 0.1;

                //try this to add a line between layers
                LineItem line = new LineItem(String.Empty, 
                    new[] { zedGraphControl1.GraphPane.XAxis.Scale.Min, zedGraphControl1.GraphPane.XAxis.Scale.Max },
                    new[] { min, min },
                    Color.Blue, SymbolType.None);
                line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                line.Line.Width = 3f;
                line.IsY2Axis = true;
                line.YAxisIndex = anAxis.axisoffset;
                FixLayerSepList.Add(line);
                zedGraphControl1.GraphPane.CurveList.Add(line);

            }
            else
            {
                anAxis.yAxis.Scale.Min = min;// * 0.999;
                anAxis.yAxis.Scale.Max = max;// * 1.001;
                //anAxis.yAxis.Scale.MinGrace = 0.1;
                //anAxis.yAxis.Scale.MaxGrace = 0.1;
            }
        }
        List<LineItem> FixLayerSepList = new List<LineItem>();

        public void openFIT(string filename)
        {
            ProcessFIT aProcessFIT = new ProcessFIT(filename);
            //MessageBox.Show(aProcessFIT.GetSummary());
            fits.Add(aProcessFIT.file, aProcessFIT);
            RefreshGraphs();
        }

        private struct Coloring
        {
            public Color fill;
            public Color color;
            public float thickness;
        }
        private Coloring GetColor(int num)
        {
            //string[] ColorBrewer = new[] { "#8dd3c7", "#ffffb3", "#bebada", "#fb8072", "#80b1d3", "#fdb462", "#b3de69", "#fccde5", "#d9d9d9", "#bc80bd", "#ccebc5", "#ffed6f" };
            string[] ColorBrewer =
            new[] { "#1b9e77", "#d95f02", "#7570b3", "#e7298a", "#66a61e", "#e6ab02", "#a6761d", "#666666" };

            Coloring aColoring = new Coloring();
            aColoring.color = ColorTranslator.FromHtml(ColorBrewer[num % ColorBrewer.Length]);
            aColoring.fill = Color.FromArgb(128, aColoring.color);

            aColoring.thickness = (float)Math.Floor((num / ColorBrewer.Length) + 2.0);
            return aColoring;
        }

        bool refreshing = true;
        public void aCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if(refreshing)
                RefreshGraphs();
        }

        private void fileButton_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            ProcessFIT pf = fits[b.Text];
            string msg = pf.summary;
            MessageBox.Show(msg);

        }

        public void CopyFitNames()
        {
            string s = "";
            foreach (KeyValuePair<string, ProcessFIT> kvp3 in fits)
            {
                ProcessFIT aProcessFIT = kvp3.Value;
                s += kvp3.Key + "\r\n";
                string fitname = kvp3.Key;

                foreach (KeyValuePair<string, List<double?>> kvp in aProcessFIT.data)
                {
                    s += kvp.Key + "\r\n";
                }
            }
            Clipboard.SetText(s);
        }

        /*
         * 2018-08-30_2974545040.fit
Altitude
Speed
HeartRate
Cadence
Power IQ
Cadence IQ
Ground Time IQ
Vertical Oscillation IQ
Elevation IQ
Form Power IQ
Leg Spring Stiffness IQ
2nd SmO2 Sensor 1337 on Location Not Set IQ
2nd THb Sensor 1337 on Location Not Set IQ
2nd O2Hb Sensor 1337 on Location Not Set IQ
2nd HHb Sensor 1337 on Location Not Set IQ
Slope
*/

        public void OptimiszeGeneral()
        {
            refreshing = false;

            int OptimizedAxis = 1;
            SetOptimizedField("Speed", "", ref OptimizedAxis);
            SetOptimizedField("HeartRate", "", ref OptimizedAxis);
            SetOptimizedField("Cadence", "", ref OptimizedAxis);
            SetOptimizedField("", "SmO2,O2Hb,HHB", ref OptimizedAxis, true);

            refreshing = true;
            RefreshGraphs();
        }

        private void SetOptimizedField(string target, string pattern, ref int OptimizedAxis, bool ignoreZero = false)
        {
            int layer = aFitControls.MaxLayer() + 1;
            bool first = true;
            string[] targets = target.Split(',');
            string[] patterns = pattern.Split(',');

            foreach (KeyValuePair<string, ProcessFIT> kvp3 in fits)
            {
                ProcessFIT aProcessFIT = kvp3.Value;
                string fitname = kvp3.Key;
                foreach (KeyValuePair<string, List<double?>> kvp in aProcessFIT.data)
                {
                    string fieldname = kvp.Key;

                    bool gottarget = false;
                    foreach (string s in targets)
                    {
                        if (!string.IsNullOrEmpty(s) && fieldname.ToLower() == s.ToLower())
                            gottarget = true;
                    }
                    bool gotpattern = false; 
                    foreach (string s in patterns)
                    {
                        if (!string.IsNullOrEmpty(s) && fieldname.ToLower().Contains(s.ToLower()))
                            gotpattern = true;
                    }

                    if (gottarget || gotpattern)
                    {
                        if(first)
                        {
                            first = false;
                            OptimizedAxis++;
                        }
                        aFitControls.setCheckedForShown(fitname, fieldname, true);
                        aFitControls.setValueForLayer(fitname, fieldname, layer);
                        aFitControls.setValueForAxisNumber(fitname, fieldname, OptimizedAxis);
                        aFitControls.setCheckedForIgnoreZero(fitname, fieldname, ignoreZero);
                    }
                }
            }

        }
    }
}
