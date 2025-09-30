using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace FlappyBird
{
    public class PipeManager
    {
        private List<Pipe> pipes;
        private Random random;
        private const float PipeSpeed = 3f;
        private const int PipeWidth = 60;
        private const int GapSize = 150;
        private const int PipeSpacing = 300;
        private int screenWidth;
        private int screenHeight;
        private int score;

        public PipeManager()
        {
            pipes = new List<Pipe>();
            random = new Random();
            score = 0;
            screenWidth = 800;
            screenHeight = 600;
        }

        public void SetScreenSize(int width, int height)
        {
            screenWidth = width;
            screenHeight = height;
        }

        public void Update()
        {
            // Mevcut boruları hareket ettir
            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                pipes[i].Update(PipeSpeed);
                
                // Ekrandan çıkan boruları kaldır
                if (pipes[i].X + pipes[i].Width < 0)
                {
                    pipes[i].Dispose();
                    pipes.RemoveAt(i);
                }
            }

            // Yeni borular oluştur
            if (pipes.Count == 0 || pipes.Last().X < screenWidth - PipeSpacing)
            {
                CreatePipePair();
            }
        }

        private void CreatePipePair()
        {
            // Gap'in merkez pozisyonunu rastgele belirle
            int gapCenter = random.Next(150, screenHeight - 150);
            
            // Üst boru
            int topPipeHeight = gapCenter - GapSize / 2;
            if (topPipeHeight > 0)
            {
                pipes.Add(new Pipe(screenWidth, 0, PipeWidth, topPipeHeight));
            }
            
            // Alt boru
            int bottomPipeY = gapCenter + GapSize / 2;
            int bottomPipeHeight = screenHeight - bottomPipeY;
            if (bottomPipeHeight > 0)
            {
                pipes.Add(new Pipe(screenWidth, bottomPipeY, PipeWidth, bottomPipeHeight));
            }
        }

        public bool CheckCollision(Bird bird)
        {
            Rectangle birdBounds = bird.GetBounds();
            
            foreach (var pipe in pipes)
            {
                if (birdBounds.IntersectsWith(pipe.GetBounds()))
                {
                    return true;
                }
            }
            
            return false;
        }

        public int GetScore(Bird bird)
        {
            // Kuşun geçtiği boruları say
            int newScore = 0;
            foreach (var pipe in pipes)
            {
                if (!pipe.IsScored && pipe.X + pipe.Width < bird.X)
                {
                    pipe.IsScored = true;
                    newScore++;
                }
            }
            
            score += newScore;
            return score;
        }

        public void Draw(Graphics g)
        {
            foreach (var pipe in pipes)
            {
                pipe.Draw(g);
            }
        }

        public void Dispose()
        {
            foreach (var pipe in pipes)
            {
                pipe.Dispose();
            }
            pipes.Clear();
        }
    }
}
