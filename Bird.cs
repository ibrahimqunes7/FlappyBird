using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird
{
    public class Bird
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Velocity { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        
        private const float Gravity = 0.4f; // Daha yumuşak yerçekimi
        private const float JumpStrength = -7f; // Daha yumuşak zıplama
        private const float MaxVelocity = 8f; // Daha yumuşak maksimum hız
        
        private Brush birdBrush;
        private Pen birdPen;

        public Bird(float x, float y)
        {
            X = x;
            Y = y;
            Velocity = 0;
            Width = 25;
            Height = 20;
            
            birdBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 255)); // Beyaz
            birdPen = new Pen(Color.FromArgb(255, 200, 200, 200), 2); // Açık gri kenar
        }

        public void Update()
        {
            // Yerçekimi uygula
            Velocity += Gravity;
            
            // Maksimum hız sınırı
            if (Velocity > MaxVelocity)
                Velocity = MaxVelocity;
            
            // Pozisyonu güncelle
            Y += Velocity;
        }

        public void Jump()
        {
            Velocity = JumpStrength;
        }

        public void Draw(Graphics g)
        {
            // Kuş gölgesi
            Rectangle shadowRect = new Rectangle((int)X + 2, (int)Y + 2, Width, Height);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
            {
                g.FillEllipse(shadowBrush, shadowRect);
            }
            
            // Kuş gövdesi (oval şekil - beyaz gradient)
            Rectangle birdRect = new Rectangle((int)X, (int)Y, Width, Height);
            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                birdRect, 
                Color.FromArgb(255, 255, 255, 255), 
                Color.FromArgb(255, 240, 240, 240), 
                LinearGradientMode.Vertical))
            {
                g.FillEllipse(gradientBrush, birdRect);
            }
            g.DrawEllipse(birdPen, birdRect);
            
            // Kuş kanatları (daha küçük ve gerçekçi)
            DrawWings(g);
            
            // Kuş gözü (daha küçük ve gerçekçi)
            DrawEyes(g);
            
            // Kuş gagası (daha küçük)
            DrawBeak(g);
            
            // Kuş kuyruğu (daha küçük)
            DrawTail(g);
        }

        private void DrawWings(Graphics g)
        {
            // Kanatların hızla hareket etmesi (daha akıcı)
            float wingOffset = (Velocity / MaxVelocity) * 6;
            
            // Kanat rengi (beyaz tonları)
            using (Brush wingBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            {
                // Sol kanat (daha büyük ve belirgin)
                Rectangle leftWing = new Rectangle((int)X - 6, (int)Y + 5 + (int)wingOffset, 16, 10);
                g.FillEllipse(wingBrush, leftWing);
                
                // Sağ kanat
                Rectangle rightWing = new Rectangle((int)X + Width - 10, (int)Y + 5 - (int)wingOffset, 16, 10);
                g.FillEllipse(wingBrush, rightWing);
                
                // Kanat detayları (daha belirgin)
                using (Pen wingPen = new Pen(Color.FromArgb(255, 180, 180, 180), 2))
                {
                    g.DrawEllipse(wingPen, leftWing);
                    g.DrawEllipse(wingPen, rightWing);
                }
                
                // Kanat içi çizgiler (daha belirgin)
                using (Pen wingDetailPen = new Pen(Color.FromArgb(255, 160, 160, 160), 1))
                {
                    // Sol kanat çizgileri
                    g.DrawLine(wingDetailPen, leftWing.X + 4, leftWing.Y + 2, leftWing.X + 4, leftWing.Y + 8);
                    g.DrawLine(wingDetailPen, leftWing.X + 8, leftWing.Y + 2, leftWing.X + 8, leftWing.Y + 8);
                    g.DrawLine(wingDetailPen, leftWing.X + 12, leftWing.Y + 2, leftWing.X + 12, leftWing.Y + 8);
                    
                    // Sağ kanat çizgileri
                    g.DrawLine(wingDetailPen, rightWing.X + 4, rightWing.Y + 2, rightWing.X + 4, rightWing.Y + 8);
                    g.DrawLine(wingDetailPen, rightWing.X + 8, rightWing.Y + 2, rightWing.X + 8, rightWing.Y + 8);
                    g.DrawLine(wingDetailPen, rightWing.X + 12, rightWing.Y + 2, rightWing.X + 12, rightWing.Y + 8);
                }
            }
        }

        private void DrawEyes(Graphics g)
        {
            // Ana göz (daha küçük)
            using (Brush eyeBrush = new SolidBrush(Color.Black))
            {
                Rectangle eyeRect = new Rectangle((int)X + 16, (int)Y + 6, 5, 5);
                g.FillEllipse(eyeBrush, eyeRect);
                
                // Göz parıltısı
                using (Brush highlightBrush = new SolidBrush(Color.White))
                {
                    Rectangle highlightRect = new Rectangle((int)X + 17, (int)Y + 7, 2, 2);
                    g.FillEllipse(highlightBrush, highlightRect);
                }
            }
        }

        private void DrawBeak(Graphics g)
        {
            // Kuş gagası (beyaz tonları)
            using (Brush beakBrush = new SolidBrush(Color.FromArgb(255, 200, 200, 200)))
            {
                Point[] beakPoints = {
                    new Point((int)X + Width, (int)Y + Height / 2),
                    new Point((int)X + Width + 6, (int)Y + Height / 2 - 2),
                    new Point((int)X + Width + 6, (int)Y + Height / 2 + 2)
                };
                g.FillPolygon(beakBrush, beakPoints);
                
                // Gaga kenarı
                using (Pen beakPen = new Pen(Color.FromArgb(255, 150, 150, 150), 1))
                {
                    g.DrawPolygon(beakPen, beakPoints);
                }
            }
        }

        private void DrawTail(Graphics g)
        {
            // Kuş kuyruğu (beyaz tonları)
            using (Brush tailBrush = new SolidBrush(Color.FromArgb(255, 200, 200, 200)))
            {
                Point[] tailPoints = {
                    new Point((int)X - 3, (int)Y + Height / 2),
                    new Point((int)X - 8, (int)Y + Height / 2 - 4),
                    new Point((int)X - 8, (int)Y + Height / 2 + 4)
                };
                g.FillPolygon(tailBrush, tailPoints);
                
                // Kuyruk kenarı
                using (Pen tailPen = new Pen(Color.FromArgb(255, 150, 150, 150), 1))
                {
                    g.DrawPolygon(tailPen, tailPoints);
                }
            }
        }

        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, Width, Height);
        }

        public void Dispose()
        {
            birdBrush?.Dispose();
            birdPen?.Dispose();
        }
    }
}
