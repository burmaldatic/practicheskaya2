using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicheskaya2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z, result;

            x = Convert.ToDouble(textBoxX.Text);
            y = Convert.ToDouble(textBoxY.Text);
            z = Convert.ToDouble(textBoxZ.Text);

            result = 5 * Math.Atan(x)
         - 0.25 * Math.Acos(x)
         * ((x + 3 * Math.Abs(x - y) + Math.Pow(x, 2))
         / (Math.Abs(x - y) * z + Math.Pow(x, 2)));

            textBoxResult.Text =
                "Практическая работа №2" + Environment.NewLine +
                "ст. гр. ИСПП 24 1/9" + Environment.NewLine +
                "Дробыш А.В." + Environment.NewLine +
                "x = " + x + Environment.NewLine +
                "y = " + y + Environment.NewLine +
                "z = " + z + Environment.NewLine +
                "Результат y = " + result;
        }
    }
}
