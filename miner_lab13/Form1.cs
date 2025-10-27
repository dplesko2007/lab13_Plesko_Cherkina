using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace miner_lab13
{
    public partial class Form1 : Form
    {
        private int[,] field = new int[3, 3];
        private bool[,] revealed = new bool[3, 3];
        private int minesCount = 3;
        private Random random = new Random();
        private Button[,] buttons = new Button[3, 3];

        public Form1()
        {
            InitializeComponent();
            InitializeButtonsArray();
        }

        private void InitializeButtonsArray()
        {
            buttons[0, 0] = button1;
            buttons[0, 1] = button2;
            buttons[0, 2] = button3;
            buttons[1, 0] = button4;
            buttons[1, 1] = button5;
            buttons[1, 2] = button6;
            buttons[2, 0] = button7;
            buttons[2, 1] = button8;
            buttons[2, 2] = button9;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitGame();
        }

        private void InitGame()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    field[i, j] = 0;
                    revealed[i, j] = false;

                    buttons[i, j].Text = "";
                    buttons[i, j].BackColor = SystemColors.Control;
                    buttons[i, j].Enabled = true;
                }
            }

            int placedMines = 0;
            while (placedMines < minesCount)
            {
                int x = random.Next(3);
                int y = random.Next(3);
                if (field[x, y] == 0)
                {
                    field[x, y] = 1;
                    placedMines++;
                }
            }
        }

        private void HandleButtonClick(int x, int y, Button btn)
        {
            if (revealed[x, y]) return;

            revealed[x, y] = true;

            if (field[x, y] == 1)
            {
                btn.Text = "Мина!";
                btn.BackColor = Color.Red;
                ShowAllMines();
                MessageBox.Show("Вы проиграли!", "Конец игры",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                InitGame();
            }
            else
            {
                int minesAround = CountMinesAround(x, y);
                if (minesAround > 0)
                {
                    btn.Text = minesAround.ToString();
                    btn.ForeColor = GetNumberColor(minesAround);
                }
                else
                {
                    btn.Text = "";
                }
                btn.BackColor = Color.LightGreen;
                btn.Enabled = false;
                if (CheckWin())
                {
                    MessageBox.Show("Поздравляем! Вы выиграли!", "Победа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    InitGame();
                }
            }
        }

        private void ShowAllMines()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (field[i, j] == 1)
                    {
                        buttons[i, j].Text = "Бомба!";
                        buttons[i, j].BackColor = Color.Red;
                    }
                }
            }
        }

        private int CountMinesAround(int x, int y)
        {
            int count = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx >= 0 && nx < 3 && ny >= 0 && ny < 3 && field[nx, ny] == 1)
                        count++;
                }
            }
            return count;
        }

        private Color GetNumberColor(int number)
        {
            switch (number)
            {
                case 1: return Color.Blue;
                case 2: return Color.Green;
                case 3: return Color.Red;
                case 4: return Color.DarkBlue;
                case 5: return Color.DarkRed;
                case 6: return Color.Teal;
                case 7: return Color.Black;
                case 8: return Color.Gray;
                default: return Color.Black;
            }
        }

        private bool CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (field[i, j] == 0 && !revealed[i, j])
                        return false;
                }
            }
            return true;
        }
        private void button1_Click(object sender, EventArgs e) { HandleButtonClick(0, 0, button1); }
        private void button2_Click(object sender, EventArgs e) { HandleButtonClick(0, 1, button2); }
        private void button3_Click(object sender, EventArgs e) { HandleButtonClick(0, 2, button3); }
        private void button4_Click(object sender, EventArgs e) { HandleButtonClick(1, 0, button4); }
        private void button5_Click(object sender, EventArgs e) { HandleButtonClick(1, 1, button5); }
        private void button6_Click(object sender, EventArgs e) { HandleButtonClick(1, 2, button6); }
        private void button7_Click(object sender, EventArgs e) { HandleButtonClick(2, 0, button7); }
        private void button8_Click(object sender, EventArgs e) { HandleButtonClick(2, 1, button8); }
        private void button9_Click(object sender, EventArgs e) { HandleButtonClick(2, 2, button9); }
    }
}