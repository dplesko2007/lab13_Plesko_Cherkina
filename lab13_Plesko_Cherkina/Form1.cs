using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab13_Plesko_Cherkina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
            label1.Text = "Начало работы";
            label1.Font = new Font("Arial", 12, FontStyle.Bold);
            label1.AutoSize = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Привет";
            label1.ForeColor = Color.Green;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "До свидания";
            label1.ForeColor = Color.Red;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = "Начало работы";
            label1.ForeColor = Color.Black;
        }
    }
}
