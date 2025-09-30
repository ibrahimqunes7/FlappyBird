using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird
{
    public class Pipe
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool IsScored { get; set; }
        
        private Brush pipeBrush;
        private Pen pipePen;

        public Pipe(float x, float y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            IsScored = false;
            
            pipeBrush = new SolidBrush(Color.FromArgb(255, 128, 128, 128)); // Gri
            pipePen = new Pen(Color.FromArgb(255, 64, 64, 64), 3); // Koyu gri kenar
        }

        public void Update(float speed)
        {
            X -= speed;
        }

        public void Draw(Graphics g)
        {
            Rectangle pipeRect = new Rectangle((int)X, (int)Y, Width, Height);
            
            // Boru gölgesi (daha büyük ve yumuşak)
            Rectangle shadowRect = new Rectangle((int)X + 4, (int)Y + 4, Width, Height);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            {
                g.FillRectangle(shadowBrush, shadowRect);
            }
            
            // Ana boru (gradient efekti)
            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                pipeRect, 
                Color.FromArgb(255, 160, 160, 160), 
                Color.FromArgb(255, 96, 96, 96), 
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(gradientBrush, pipeRect);
            }
            g.DrawRectangle(pipePen, pipeRect);
            
            // Boru detayları
            DrawPipeDetails(g, pipeRect);
            
            // Boru üstü (3D efekt)
            DrawPipeTop(g, pipeRect);
        }

        private void DrawPipeDetails(Graphics g, Rectangle pipeRect)
        {
            // Modern boru desenleri (gri tonları)
            using (Pen detailPen = new Pen(Color.FromArgb(255, 80, 80, 80), 2))
            {
                // Dikey çizgiler (daha kalın ve az)
                for (int i = 0; i < Height; i += 25)
                {
                    g.DrawLine(detailPen, pipeRect.X + 8, pipeRect.Y + i, pipeRect.X + 8, pipeRect.Y + i + 15);
                    g.DrawLine(detailPen, pipeRect.X + Width - 8, pipeRect.Y + i, pipeRect.X + Width - 8, pipeRect.Y + i + 15);
                }
                
                // Yatay çizgiler
                for (int i = 0; i < Width; i += 20)
                {
                    g.DrawLine(detailPen, pipeRect.X + i, pipeRect.Y + 8, pipeRect.X + i + 15, pipeRect.Y + 8);
                    g.DrawLine(detailPen, pipeRect.X + i, pipeRect.Y + Height - 8, pipeRect.X + i + 15, pipeRect.Y + Height - 8);
                }
            }
            
            // Boru içi desenler (açık gri)
            using (Brush patternBrush = new SolidBrush(Color.FromArgb(100, 200, 200, 200)))
            {
                for (int i = 0; i < Height; i += 30)
                {
                    for (int j = 0; j < Width; j += 30)
                    {
                        Rectangle patternRect = new Rectangle(pipeRect.X + j, pipeRect.Y + i, 8, 8);
                        g.FillEllipse(patternBrush, patternRect);
                    }
                }
            }
        }

        private void DrawPipeTop(Graphics g, Rectangle pipeRect)
        {
            // Boru üstü (3D efekt için)
            Rectangle topRect = new Rectangle(pipeRect.X, pipeRect.Y - 8, pipeRect.Width, 8);
            
            // Üst gölge
            using (Brush topShadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(topShadowBrush, topRect);
            }
            
            // Üst yüzey (gri gradient)
            using (LinearGradientBrush topBrush = new LinearGradientBrush(
                topRect, 
                Color.FromArgb(255, 180, 180, 180), 
                Color.FromArgb(255, 120, 120, 120), 
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(topBrush, topRect);
            }
            
            // Üst kenar
            using (Pen topPen = new Pen(Color.FromArgb(255, 100, 100, 100), 2))
            {
                g.DrawRectangle(topPen, topRect);
            }
        }

        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, Width, Height);
        }

        public void Dispose()
        {
            pipeBrush?.Dispose();
            pipePen?.Dispose();
        }
    }
}
