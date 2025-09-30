using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class GameForm : Form
    {
        private System.Windows.Forms.Timer gameTimer;
        private Bird bird;
        private PipeManager pipeManager;
        private int score;
        private bool gameStarted;
        private bool gameOver;
        private Font scoreFont;
        private Font gameOverFont;
        private Brush scoreBrush;
        private Brush gameOverBrush;

        public GameForm()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            this.Text = "Flappy Bird";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.SkyBlue;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            // Timer ayarları
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // 60 FPS (daha akıcı)
            gameTimer.Tick += GameTimer_Tick;

            // Font ve brush ayarları
            scoreFont = new Font("Arial", 24, FontStyle.Bold);
            gameOverFont = new Font("Arial", 36, FontStyle.Bold);
            scoreBrush = new SolidBrush(Color.White);
            gameOverBrush = new SolidBrush(Color.Red);

            // Event handlers
            this.Paint += GameForm_Paint;
            this.KeyDown += GameForm_KeyDown;
        }

        private void InitializeGame()
        {
            bird = new Bird(100, 200);
            pipeManager = new PipeManager();
            score = 0;
            gameStarted = false;
            gameOver = false;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameOver)
            {
                // Kuşu güncelle
                bird.Update();

                // Boruları güncelle
                pipeManager.Update();

                // Çarpışma kontrolü
                if (pipeManager.CheckCollision(bird) || bird.Y < 0 || bird.Y > this.ClientSize.Height - bird.Height)
                {
                    GameOver();
                }

                // Skor güncelleme
                score = pipeManager.GetScore(bird);

                // Ekranı yenile
                this.Invalidate();
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (!gameStarted)
                {
                    StartGame();
                }
                else if (!gameOver)
                {
                    bird.Jump();
                }
                else
                {
                    RestartGame();
                }
            }
        }

        private void StartGame()
        {
            gameStarted = true;
            gameTimer.Start();
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
        }

        private void RestartGame()
        {
            InitializeGame();
            StartGame();
        }

        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Gradient arka plan
            DrawBackground(g);

            // Boruları çiz
            pipeManager.Draw(g);

            // Kuşu çiz
            bird.Draw(g);

            // Skoru çiz
            DrawScore(g);

            // Oyun durumu mesajları
            DrawGameMessages(g);
        }

        private void DrawBackground(Graphics g)
        {
            // Gradient arka plan
            Rectangle rect = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, 
                Color.LightBlue, Color.SkyBlue, LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, rect);
            }

            // Bulutlar
            DrawClouds(g);
        }

        private void DrawClouds(Graphics g)
        {
            Brush cloudBrush = new SolidBrush(Color.White);
            
            // Bulut 1
            g.FillEllipse(cloudBrush, 100, 50, 40, 30);
            g.FillEllipse(cloudBrush, 120, 45, 50, 35);
            g.FillEllipse(cloudBrush, 140, 50, 40, 30);
            
            // Bulut 2
            g.FillEllipse(cloudBrush, 300, 80, 35, 25);
            g.FillEllipse(cloudBrush, 315, 75, 45, 30);
            g.FillEllipse(cloudBrush, 330, 80, 35, 25);
            
            // Bulut 3
            g.FillEllipse(cloudBrush, 500, 40, 30, 20);
            g.FillEllipse(cloudBrush, 515, 35, 40, 25);
            g.FillEllipse(cloudBrush, 530, 40, 30, 20);
            
            cloudBrush.Dispose();
        }

        private void DrawScore(Graphics g)
        {
            // Skor arka planı
            Rectangle scoreRect = new Rectangle(5, 5, 200, 40);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
            {
                g.FillRectangle(bgBrush, scoreRect);
            }
            
            // Skor metni
            g.DrawString($"Skor: {score}", scoreFont, scoreBrush, 10, 10);
        }

        private void DrawGameMessages(Graphics g)
        {
            if (!gameStarted)
            {
                // Başlangıç mesajı
                string message = "SPACE tuşuna basın";
                SizeF textSize = g.MeasureString(message, gameOverFont);
                float x = (this.ClientSize.Width - textSize.Width) / 2;
                float y = this.ClientSize.Height / 2 - 50;
                
                // Gölge efekti
                g.DrawString(message, gameOverFont, new SolidBrush(Color.Black), x + 2, y + 2);
                g.DrawString(message, gameOverFont, gameOverBrush, x, y);
            }
            else if (gameOver)
            {
                // Oyun bitti mesajı
                string gameOverText = "OYUN BİTTİ!";
                string restartText = "SPACE ile yeniden başla";
                
                SizeF gameOverSize = g.MeasureString(gameOverText, gameOverFont);
                SizeF restartSize = g.MeasureString(restartText, scoreFont);
                
                float gameOverX = (this.ClientSize.Width - gameOverSize.Width) / 2;
                float restartX = (this.ClientSize.Width - restartSize.Width) / 2;
                float y = this.ClientSize.Height / 2 - 50;
                
                // Gölge efektleri
                g.DrawString(gameOverText, gameOverFont, new SolidBrush(Color.Black), gameOverX + 2, y + 2);
                g.DrawString(restartText, scoreFont, new SolidBrush(Color.Black), restartX + 2, y + 50);
                
                // Ana metinler
                g.DrawString(gameOverText, gameOverFont, gameOverBrush, gameOverX, y);
                g.DrawString(restartText, scoreFont, scoreBrush, restartX, y + 48);
            }
        }
    }
}
