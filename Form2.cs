using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1
{
    public partial class Form2 : Form
    {
        public double[,] Kernel { get; private set; }

        public Form2()
        {
            InitializeComponent();
            tb00.Text = "1";
            tb01.Text = "1";
            tb02.Text = "1";

            tb10.Text = "1";
            tb11.Text = "1";
            tb12.Text = "1";

            tb20.Text = "1";
            tb21.Text = "1";
            tb22.Text = "1";
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            Kernel = new double[3, 3];

            Kernel[0, 0] = Convert.ToDouble(tb00.Text);
            Kernel[0, 1] = Convert.ToDouble(tb01.Text);
            Kernel[0, 2] = Convert.ToDouble(tb02.Text);

            Kernel[1, 0] = Convert.ToDouble(tb10.Text);
            Kernel[1, 1] = Convert.ToDouble(tb11.Text);
            Kernel[1, 2] = Convert.ToDouble(tb12.Text);

            Kernel[2, 0] = Convert.ToDouble(tb20.Text);
            Kernel[2, 1] = Convert.ToDouble(tb21.Text);
            Kernel[2, 2] = Convert.ToDouble(tb22.Text);

            DialogResult = DialogResult.OK;

            Close();
        }
    }
}
