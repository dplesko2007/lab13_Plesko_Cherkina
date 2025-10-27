using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace z3_Lab13
{
    public partial class Form1 : Form
    {
        private Point[] originalLocations = new Point[4];
        private Size[] originalSizes = new Size[4];

        public Form1()
        {
            InitializeComponent();
            SaveOriginalPositions();
        }

        private void SaveOriginalPositions()
        {
            originalLocations[0] = button1.Location;
            originalLocations[1] = button2.Location;
            originalLocations[2] = button3.Location;
            originalLocations[3] = button4.Location;

            originalSizes[0] = button1.Size;
            originalSizes[1] = button2.Size;
            originalSizes[2] = button3.Size;
            originalSizes[3] = button4.Size;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Text = "Кнопка 1";
            button2.Text = "Кнопка 2";
            button3.Text = "Кнопка 3";
            button4.Text = "Кнопка 4";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            button2.Size = new Size(rnd.Next(60, 150), rnd.Next(30, 80));
            button2.Location = new Point(rnd.Next(20, 200), rnd.Next(20, 150));

            button3.Size = new Size(button3.Width + 10, button3.Height + 5);
            button3.Location = new Point(button3.Location.X - 5, button3.Location.Y - 5);

            button4.Location = new Point(
                this.ClientSize.Width - button4.Width - 20,
                this.ClientSize.Height - button4.Height - 20
            );

            button1.Text = "Изменено!";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            int size1 = rnd.Next(50, 100);
            button1.Size = new Size(size1, size1);
            button1.Location = new Point(rnd.Next(10, 100), rnd.Next(10, 100));

            button3.Size = new Size(
                Math.Max(30, button3.Width - 15),
                Math.Max(20, button3.Height - 10)
            );

            button4.Location = new Point(
                (this.ClientSize.Width - button4.Width) / 2,
                (this.ClientSize.Height - button4.Height) / 2
            );

            button2.Text = "Готово!";
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Random rnd = new Random();

            button1.Size = new Size(40, 80);
            button1.Location = new Point(10, 10);

            button2.Size = new Size(120, 30);
            button2.Location = new Point(10, 100);

            button3.Size = new Size(rnd.Next(50, 120), rnd.Next(25, 60));
            button3.Location = new Point(rnd.Next(150, 300), rnd.Next(50, 200));

            button4.Location = originalLocations[3];
            button4.Size = originalSizes[3];

            button4.Text = "Сброс";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button1.Location = originalLocations[0];
            button1.Size = originalSizes[0];
            button1.Text = "Кнопка 1";

            button2.Location = originalLocations[1];
            button2.Size = originalSizes[1];
            button2.Text = "Кнопка 2";

            button3.Location = originalLocations[2];
            button3.Size = originalSizes[2];
            button3.Text = "Кнопка 3";

            button4.Location = originalLocations[3];
            button4.Size = originalSizes[3];
            button4.Text = "Кнопка 4";

            button3.Text = "Все сброшено!";
        }
    }
}