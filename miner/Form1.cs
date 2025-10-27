using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace miner
{
    public partial class Form1 : Form
    {
        private Button[,] gameButtons;
        private bool[,] mines;
        private int[,] numbers;
        private Random random;
        private int totalMines = 3;
        private int safeCellsOpened = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Настройка формы
            this.Size = new Size(250, 280);
            this.Text = "Сапёр 3x3";
            this.BackColor = SystemColors.Control;

            // Создаем игровое поле
            CreateGameField();

            // Инициализируем игру
            NewGame();
        }

        private void CreateGameField()
        {
            gameButtons = new Button[3, 3];
            mines = new bool[3, 3];
            numbers = new int[3, 3];
            random = new Random();

            // Создаем 9 кнопок
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(60, 60);
                    btn.Location = new Point(col * 65 + 20, row * 65 + 20);
                    btn.Font = new Font("Arial", 14, FontStyle.Bold);
                    btn.BackColor = SystemColors.Control;
                    btn.ForeColor = Color.Black;
                    btn.Tag = new Point(row, col);
                    btn.Click += GameButton_Click;

                    gameButtons[row, col] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        private void NewGame()
        {
            // Сбрасываем счетчик
            safeCellsOpened = 0;
            this.BackColor = SystemColors.Control;

            // Очищаем поле
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    gameButtons[row, col].Text = "";
                    gameButtons[row, col].BackColor = SystemColors.Control;
                    gameButtons[row, col].Enabled = true;
                    gameButtons[row, col].ForeColor = Color.Black;
                    mines[row, col] = false;
                    numbers[row, col] = 0;
                }
            }

            // Расставляем мины
            PlaceMines();

            // Считаем цифры
            CalculateNumbers();
        }

        private void PlaceMines()
        {
            int placed = 0;
            while (placed < totalMines)
            {
                int row = random.Next(3);
                int col = random.Next(3);

                if (!mines[row, col])
                {
                    mines[row, col] = true;
                    placed++;
                }
            }
        }

        private void CalculateNumbers()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (!mines[row, col])
                    {
                        int count = 0;
                        // Проверяем соседей
                        for (int i = -1; i <= 1; i++)
                        {
                            for (int j = -1; j <= 1; j++)
                            {
                                int newRow = row + i;
                                int newCol = col + j;
                                if (newRow >= 0 && newRow < 3 && newCol >= 0 && newCol < 3)
                                {
                                    if (mines[newRow, newCol])
                                    {
                                        count++;
                                    }
                                }
                            }
                        }
                        numbers[row, col] = count;
                    }
                }
            }
        }

        private void GameButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            Point position = (Point)clickedButton.Tag;
            int row = position.X;
            int col = position.Y;

            if (mines[row, col])
            {
                // Нажали на мину
                clickedButton.Text = "💣";
                clickedButton.BackColor = Color.Red;
                clickedButton.ForeColor = Color.White;
                this.BackColor = Color.Orange;

                // Показываем все мины
                ShowAllMines();

                MessageBox.Show("БУМ! Вы наступили на мину!\nИгра окончена.", "Поражение");
                NewGame();
            }
            else
            {
                // Безопасная клетка
                safeCellsOpened++;
                clickedButton.Enabled = false;

                if (numbers[row, col] > 0)
                {
                    clickedButton.Text = numbers[row, col].ToString();
                    clickedButton.BackColor = Color.LightGreen;

                    // Цвета для цифр
                    switch (numbers[row, col])
                    {
                        case 1: clickedButton.ForeColor = Color.Blue; break;
                        case 2: clickedButton.ForeColor = Color.Green; break;
                        case 3: clickedButton.ForeColor = Color.Red; break;
                    }
                }
                else
                {
                    clickedButton.Text = "";
                    clickedButton.BackColor = Color.LightGray;
                }

                // Проверяем победу
                if (safeCellsOpened >= 6) // 9 клеток - 3 мины = 6 безопасных
                {
                    MessageBox.Show("Поздравляем! Вы нашли все безопасные клетки!", "Победа!");
                    NewGame();
                }
            }
        }

        private void ShowAllMines()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (mines[row, col])
                    {
                        gameButtons[row, col].Text = "💣";
                        gameButtons[row, col].BackColor = Color.Red;
                        gameButtons[row, col].ForeColor = Color.White;
                    }
                }
            }
        }

        // Эти методы оставляем пустыми (они создались автоматически)
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button9_Click(object sender, EventArgs e) { }
    }
}