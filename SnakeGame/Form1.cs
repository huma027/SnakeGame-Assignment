using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Drawing.Imaging;

namespace MySnakeGame
{
    public partial class Form1 : Form
    {

        private List<Circle> Snake = new List<Circle>();
        private Circle food = new Circle();

        int maxWidth;
        int maxHeight;

        int score;

        Random rand = new Random();

        bool goLeft, goRight, goDown, goUp;
        bool isPaused = false;


        public Form1()
        {
            InitializeComponent();

            startButton.PreviewKeyDown += AllowArrowKeys;
            PauseBtn.PreviewKeyDown += AllowArrowKeys;
            RestartBtn.PreviewKeyDown += AllowArrowKeys;
            picCanvas.PreviewKeyDown += AllowArrowKeys;

            this.KeyPreview = true;
            this.KeyDown += KeyIsDown;
            this.KeyUp += KeyIsUp;

            new Settings();
            gameTimer.Interval = 100;
        }
        private void AllowArrowKeys(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up ||
                e.KeyCode == Keys.Down ||
                e.KeyCode == Keys.Left ||
                e.KeyCode == Keys.Right)
            {
                e.IsInputKey = true;
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Left && Settings.directions != "right")
            {
                goLeft = true;
                goRight = false;
                goUp = false;
                goDown = false;
            }
            if (e.KeyCode == Keys.Right && Settings.directions != "left")
            {
                goRight = true;
                goLeft = false;
                goUp = false;
                goDown = false;
            }
            if (e.KeyCode == Keys.Up && Settings.directions != "down")
            {
                goUp = true;
                goDown = false;
                goLeft = false;
                goRight = false;
            }
            if (e.KeyCode == Keys.Down && Settings.directions != "up")
            {
                goDown = true;
                goUp = false;
                goLeft = false;
                goRight = false;
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }
        } 

        private void StartGame(object sender, EventArgs e)
        {
            RestartGame();
        }


        private void GameTimerEvent(object sender, EventArgs e)
        {

            if (isPaused)
            {
                return;
            }

            if (goLeft)
            {
                Settings.directions = "left";
            }
            if (goRight)
            {
                Settings.directions = "right";
            }
            if (goDown)
            {
                Settings.directions = "down";
            }
            if (goUp)
            {
                Settings.directions = "up";
            }


            for (int i = Snake.Count - 1; i >= 0; i--)
            {
                if (i == 0)
                {
                    switch (Settings.directions)
                    {
                        case "left":
                            Snake[i].X--;
                            break;
                        case "right":
                            Snake[i].X++;
                            break;
                        case "down":
                            Snake[i].Y++;
                            break;
                        case "up":
                            Snake[i].Y--;
                            break;
                    }


                    if (Snake[i].X < 0 || Snake[i].X > maxWidth || Snake[i].Y < 0 || Snake[i].Y > maxHeight)
                    {
                        GameOver();
                        return;
                    }

                    if (Snake[i].X == food.X && Snake[i].Y == food.Y)
                    {
                        EatFood();
                    }

                    for (int j = 1; j < Snake.Count; j++)
                    {
                        if (Snake[i].X == Snake[j].X && Snake[i].Y == Snake[j].Y)
                        {
                            GameOver();
                            return;
                        }
                    }
                }
                else
                {
                    Snake[i].X = Snake[i - 1].X;
                    Snake[i].Y = Snake[i - 1].Y;
                }
            }

            picCanvas.Invalidate();
        }

        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;

            // Draw the grid
            DrawGrid(canvas);

            Brush snakeColour;

            for (int i = 0; i < Snake.Count; i++)
            {
                if (i == 0)
                {
                    snakeColour = Brushes.Black;
                }
                else
                {
                    snakeColour = Brushes.Aquamarine;
                }

                canvas.FillEllipse(snakeColour, new Rectangle
                    (
                    Snake[i].X * Settings.Width,
                    Snake[i].Y * Settings.Height,
                    Settings.Width, Settings.Height
                    ));
            }

            canvas.FillEllipse(Brushes.DarkRed, new Rectangle
            (
            food.X * Settings.Width,
            food.Y * Settings.Height,
            Settings.Width, Settings.Height
            ));
        }

        private void DrawGrid(Graphics canvas)
        {
            // Create a light gray pen for grid lines
            Pen gridPen = new Pen(Color.LightGray, 1);

            // Draw vertical lines
            for (int x = 0; x <= picCanvas.Width; x += Settings.Width)
            {
                canvas.DrawLine(gridPen, x, 0, x, picCanvas.Height);
            }

            // Draw horizontal lines
            for (int y = 0; y <= picCanvas.Height; y += Settings.Height)
            {
                canvas.DrawLine(gridPen, 0, y, picCanvas.Width, y);
            }

            gridPen.Dispose();
        }

        private void PauseBtn_Click(object sender, EventArgs e)
        {

            if (!isPaused)
            {

                isPaused = true;
                PauseBtn.Text = "Resume";
            }
            else
            {

                isPaused = false;
                PauseBtn.Text = "Pause";
            }
        }

        private void RestartBtn_Click(object sender, EventArgs e)
        {

            RestartGame();
        }
        private void RestartGame()
        {
            maxWidth = picCanvas.Width / Settings.Width - 1;
            maxHeight = picCanvas.Height / Settings.Height - 1;

            Snake.Clear();

            startButton.Enabled = false;
            PauseBtn.Enabled = true;
            RestartBtn.Enabled = true;


            isPaused = false;
            PauseBtn.Text = "Pause";


            goLeft = false;
            goRight = false;
            goUp = false;
            goDown = false;

            Settings.directions = "right";

            score = 0;
            txtScore.Text = "Score: " + score;

            Circle head = new Circle { X = 10, Y = 5 };
            Snake.Add(head);

            for (int i = 0; i < 3; i++)
            {
                Circle body = new Circle();
                Snake.Add(body);
            }

            food = new Circle { X = rand.Next(2, maxWidth), Y = rand.Next(2, maxHeight) };

            gameTimer.Start();
            picCanvas.Focus();
        }

        private void EatFood()
        {
            score += 1;

            txtScore.Text = "Score: " + score;

            Circle body = new Circle
            {
                X = Snake[Snake.Count - 1].X,
                Y = Snake[Snake.Count - 1].Y
            };

            Snake.Add(body);

            food = new Circle { X = rand.Next(2, maxWidth), Y = rand.Next(2, maxHeight) };
        }

        private void GameOver()
        {
            gameTimer.Stop();
            startButton.Enabled = true;
            PauseBtn.Enabled = false;
            RestartBtn.Enabled = false;


            isPaused = false;
            PauseBtn.Text = "Pause";

            MessageBox.Show("Game Over! Your Score: " + score, "Game Over");
        }


    }
}