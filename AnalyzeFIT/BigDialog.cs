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
    public partial class BigDialog : Form
    {
        public BigDialog(string text)
        {
            InitializeComponent();
            textBox1.Text = text.Replace("\n", "\r\n");
            textBox1.Select(0, 0);
            WindowState = FormWindowState.Maximized;
        }
    }
}
