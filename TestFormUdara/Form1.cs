using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestFormUdara
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int no1 = Convert.ToInt32(textBox1.Text);
            int no2 = Convert.ToInt32(textBox2.Text);
            int tot = no1 + no2;
            textBox3.Text = tot.ToString();
        }
    }
}
