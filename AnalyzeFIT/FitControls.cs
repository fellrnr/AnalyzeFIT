using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AnalyzeFIT
{
    class FitControls
    {

        public class FitCheckBox : CheckBox
        {
            public string FitName;
            public string DataName;
            public int row;
            public int column;
        }

        public FitControls(TableLayoutPanel datafieldTable, AnalyzerModel anAnalyzerModel)
        {
            this.datafieldTable = datafieldTable;
            this.anAnalyzerModel = anAnalyzerModel;
        }

        public void AddFit(ProcessFIT aProcessFIT, int column, int metacolumn)
        {
            string fitname = aProcessFIT.file;
            Dictionary<string, FitCheckBox> cbs = new Dictionary<string, FitCheckBox>();
            Checkboxes.Add(fitname, cbs);

            Dictionary<string, NumericUpDown> nuds = new Dictionary<string, NumericUpDown>();
            Smoothers.Add(fitname, nuds);

            Dictionary<string, CheckBox> fbs = new Dictionary<string, CheckBox>();
            Fillers.Add(fitname, fbs);

            Dictionary<string, NumericUpDown> tuds = new Dictionary<string, NumericUpDown>();
            Thickness.Add(fitname, tuds);

            Dictionary<string, CheckBox> zbs = new Dictionary<string, CheckBox>();
            IgnoreZero.Add(fitname, zbs);

            Dictionary<string, NumericUpDown> anuds = new Dictionary<string, NumericUpDown>();
            AxisNumber.Add(fitname, anuds);

            Dictionary<string, NumericUpDown> lnuds = new Dictionary<string, NumericUpDown>();
            Layer.Add(fitname, lnuds);


            foreach (KeyValuePair<string, List<double?>> kvp in aProcessFIT.data)
            {

                FitCheckBox ShowCheckBox = new FitCheckBox();
                ShowCheckBox.Name = kvp.Key;
                ShowCheckBox.Text = kvp.Key;
                ShowCheckBox.FitName = fitname;
                ShowCheckBox.DataName = kvp.Key;

                //ShowCheckBox.BackColor = Color.Red;
                ShowCheckBox.AutoSize = true;
                ShowCheckBox.CheckedChanged += new System.EventHandler(this.aCheckBox_CheckedChanged);

                int row;
                if (ShowCheckBoxRows.ContainsKey(kvp.Key))
                {
                    row = ShowCheckBoxRows[kvp.Key];
                }
                else
                {
                    row = lastRow++;
                    ShowCheckBoxRows.Add(kvp.Key, row);
                }
                ShowCheckBox.row = row;
                ShowCheckBox.column = column;

                datafieldTable.Controls.Add(ShowCheckBox, column, row);


                string meta = Utils.MetaData(kvp.Value);
                datafieldTable.Controls.Add(new Label { Text = meta, AutoSize = true }, metacolumn, row);

                //tableLayoutPanel1.Controls.Add(SmoothedNUD, column + 1, row);
                //tableLayoutPanel1.Controls.Add(FillCheckBox, column + 2, row);
                //tableLayoutPanel1.Controls.Add(ThicknessNUD, column + 3, row);
                //tableLayoutPanel1.Controls.Add(ZeroCheckBox, column + 4, row);
                cbs.Add(kvp.Key, ShowCheckBox);
                //nuds.Add(kvp.Key, SmoothedNUD);
                //fbs.Add(kvp.Key, FillCheckBox);
                //tuds.Add(kvp.Key, ThicknessNUD);
                //zbs.Add(kvp.Key, ZeroCheckBox);

            }
        }

        public void aCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            FitCheckBox ShowCheckBox = (FitCheckBox)sender;
            string FitName = ShowCheckBox.FitName;
            string DataName = ShowCheckBox.DataName;

            if(!Checkboxes[FitName][DataName].Checked)
                Checkboxes[FitName][DataName].ForeColor = Color.Black;

            if (!Smoothers[FitName].ContainsKey(DataName))
            {
                Dictionary<string, NumericUpDown> nuds = Smoothers[FitName];
                Dictionary<string, CheckBox> fbs = Fillers[FitName];
                Dictionary<string, NumericUpDown> tuds = Thickness[FitName];
                Dictionary<string, CheckBox> zbs = IgnoreZero[FitName];
                Dictionary<string, NumericUpDown> anuds = AxisNumber[FitName];
                Dictionary<string, NumericUpDown> lnuds = Layer[FitName];


                CheckBox FillCheckBox = new CheckBox();
                FillCheckBox.Name = DataName + "Fill";
                FillCheckBox.Text = "";
                //FillCheckBox.BackColor = Color.Red;
                FillCheckBox.AutoSize = true;
                FillCheckBox.CheckedChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);

                NumericUpDown SmoothedNUD = new NumericUpDown();
                SmoothedNUD.Name = DataName;
                SmoothedNUD.Value = 0;
                SmoothedNUD.Increment = 0.1M;
                SmoothedNUD.Minimum = 0;
                SmoothedNUD.Maximum = 100;
                SmoothedNUD.DecimalPlaces = 1;
                SmoothedNUD.AutoSize = true;
                SmoothedNUD.ValueChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);


                CheckBox ZeroCheckBox = new CheckBox();
                ZeroCheckBox.Name = DataName + "Zero";
                ZeroCheckBox.Text = "";
                ZeroCheckBox.AutoSize = true;
                ZeroCheckBox.CheckedChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);


                NumericUpDown ThicknessNUD = new NumericUpDown();
                ThicknessNUD.Name = DataName + "Thickness";
                ThicknessNUD.Value = 0;
                ThicknessNUD.Increment = 0.5M;
                ThicknessNUD.Minimum = 0;
                ThicknessNUD.Maximum = 10;
                ThicknessNUD.DecimalPlaces = 1;
                ThicknessNUD.AutoSize = true;
                ThicknessNUD.ValueChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);


                NumericUpDown LayerNUD = new NumericUpDown();
                LayerNUD.Name = DataName + "Layer";
                LayerNUD.Value = 0;
                LayerNUD.Increment = 1M;
                LayerNUD.Minimum = 0;
                LayerNUD.Maximum = 10;
                LayerNUD.DecimalPlaces = 0;
                LayerNUD.AutoSize = true;
                LayerNUD.ValueChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);

                NumericUpDown AxisNumberNUD = new NumericUpDown();
                AxisNumberNUD.Name = DataName + "AxisNumber";
                AxisNumberNUD.Value = 0;
                AxisNumberNUD.Increment = 1;
                AxisNumberNUD.Minimum = 0;
                AxisNumberNUD.Maximum = 10;
                AxisNumberNUD.DecimalPlaces = 0;
                AxisNumberNUD.AutoSize = true;
                AxisNumberNUD.ValueChanged += new System.EventHandler(anAnalyzerModel.aCheckBox_CheckedChanged);



                int row = ShowCheckBox.row;
                int column = ShowCheckBox.column;
                datafieldTable.SuspendLayout();
                datafieldTable.Controls.Add(SmoothedNUD, column + 1, row);
                datafieldTable.Controls.Add(FillCheckBox, column + 2, row);
                datafieldTable.Controls.Add(ThicknessNUD, column + 3, row);
                datafieldTable.Controls.Add(ZeroCheckBox, column + 4, row);
                datafieldTable.Controls.Add(LayerNUD, column + 5, row);
                datafieldTable.Controls.Add(AxisNumberNUD, column + 6, row);
                datafieldTable.ResumeLayout();
                nuds.Add(DataName, SmoothedNUD);
                fbs.Add(DataName, FillCheckBox);
                tuds.Add(DataName, ThicknessNUD);
                zbs.Add(DataName, ZeroCheckBox);
                anuds.Add(DataName, AxisNumberNUD);
                lnuds.Add(DataName, LayerNUD);
            }

            anAnalyzerModel.aCheckBox_CheckedChanged(sender, e);
        }


        TableLayoutPanel datafieldTable;
        Dictionary<string, Dictionary<string, FitCheckBox>> Checkboxes = new Dictionary<string, Dictionary<string, FitCheckBox>>();
        public bool isCheckedForShown(string fit, string data)
        {
            return Checkboxes[fit][data].Checked;
        }
        public void setCheckedForShown(string fit, string data, bool set)
        {
            Checkboxes[fit][data].Checked = set;
        }

        public void setShownColor(string fit, string data, Color aColor)
        {
            Checkboxes[fit][data].ForeColor = aColor;
        }

        Dictionary<string, Dictionary<string, NumericUpDown>> Smoothers = new Dictionary<string, Dictionary<string, NumericUpDown>>();
        public decimal ValueForSmoothers(string fit, string data)
        {
            return Smoothers[fit][data].Value;
        }
        Dictionary<string, Dictionary<string, CheckBox>> Fillers = new Dictionary<string, Dictionary<string, CheckBox>>();
        public bool isCheckedForFillers(string fit, string data)
        {
            return Fillers[fit][data].Checked;
        }
        Dictionary<string, Dictionary<string, NumericUpDown>> Thickness = new Dictionary<string, Dictionary<string, NumericUpDown>>();
        public decimal ValueForThickness(string fit, string data)
        {
            return Thickness[fit][data].Value;
        }
        Dictionary<string, Dictionary<string, CheckBox>> IgnoreZero = new Dictionary<string, Dictionary<string, CheckBox>>();
        public bool isCheckedForIgnoreZero(string fit, string data)
        {
            return IgnoreZero[fit][data].Checked;
        }
        public void setCheckedForIgnoreZero(string fit, string data, bool set)
        {
            IgnoreZero[fit][data].Checked = set;
        }


        Dictionary<string, Dictionary<string, NumericUpDown>> AxisNumber = new Dictionary<string, Dictionary<string, NumericUpDown>>();
        public int ValueForAxisNumber(string fit, string data)
        {
            return (int)AxisNumber[fit][data].Value;
        }
        public void setValueForAxisNumber(string fit, string data, int axis)
        {
            AxisNumber[fit][data].Value = axis;
        }

        Dictionary<string, Dictionary<string, NumericUpDown>> Layer = new Dictionary<string, Dictionary<string, NumericUpDown>>();
        public int ValueForLayer(string fit, string data)
        {
            return (int)Layer[fit][data].Value;
        }
        public void setValueForLayer(string fit, string data, int layer)
        {
            Layer[fit][data].Value = layer;
        }
        public int MaxLayer()
        {
            int max = 0;
            foreach (KeyValuePair<string, Dictionary<string, NumericUpDown>> kvp1 in Layer)
            {
                foreach (KeyValuePair<string, NumericUpDown> kvp2 in kvp1.Value)
                {
                    if (isCheckedForShown(kvp1.Key, kvp2.Key))
                    {
                        max = Math.Max(max, (int)kvp2.Value.Value);
                    }
                }
            }
            return (int)max;
        }



        Dictionary<string, int> ShowCheckBoxRows = new Dictionary<string, int>();
        Dictionary<string, int> SmoothCheckBoxRows = new Dictionary<string, int>();

        AnalyzerModel anAnalyzerModel;
        int lastRow = 1;
    }
}
