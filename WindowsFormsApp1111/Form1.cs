using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1111
{
    public partial class Form1 : Form
    {
        private int score;
        private Random random;
        private Timer timer;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            score = 0;
            random = new Random();

            // Настройка таймера
            timer = new Timer();
            timer.Interval = 1000; // Хомяк будет появляться каждую секунду
            timer.Tick += Timer_Tick;
            timer.Start();

            // Настройка PictureBox

            pictureBoxHamster.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxHamster.Click += PictureBoxHamster_Click;

            // Изначально скрываем хомяка
            pictureBoxHamster.Visible = false;

            // Генерируем начальное положение хомяка
            GenerateHamsterPosition();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            GenerateHamsterPosition(); // Генерируем новое положение хомяка
        }

        private void GenerateHamsterPosition()
        {
            int x = random.Next(0, this.ClientSize.Width - pictureBoxHamster.Width);
            int y = random.Next(0, this.ClientSize.Height - pictureBoxHamster.Height);
            pictureBoxHamster.Location = new Point(x, y);
            pictureBoxHamster.Visible = true; // Показываем хомяка
        }
        private void label1_Click(object sender, EventArgs e)
        {
            // Ваш код для обработки клика по label1
        }


        private void PictureBoxHamster_Click(object sender, EventArgs e)
        {
            score++;
            labelScore.Text = $"Score: {score}"; // Обновляем счет
            pictureBoxHamster.Visible = false; // Скрываем хомяка после клика
        }
    }
}
