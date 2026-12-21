using System;
using System.Drawing;

namespace Space_Shooter_2D.Entities
{
    public class Obstacle : GameObject
    {
        private readonly float rotation;
        private readonly Color color;

        public Obstacle(float x, float y, float size, float speed, Random random)
            : base(x, y, size, size)
        {
            Velocity = new PointF((float)(random.NextDouble() - 0.5) * 1.4f, speed);
            rotation = random.Next(0, 360);
            color = Color.FromArgb(150, random.Next(90, 180), random.Next(100, 190), random.Next(120, 210));
        }

        public override void Update()
        {
            Position.X += Velocity.X;
            Position.Y += Velocity.Y;
        }

        public override void Draw(Graphics g)
        {
            if (!IsActive) return;

            using (SolidBrush brush = new SolidBrush(color))
            using (Pen outline = new Pen(Color.FromArgb(220, Color.White), 2))
            {
                g.TranslateTransform(Position.X + Size.Width / 2f, Position.Y + Size.Height / 2f);
                g.RotateTransform(rotation + Position.Y * 0.15f);
                PointF[] points =
                {
                    new PointF(-Size.Width * 0.42f, -Size.Height * 0.25f),
                    new PointF(-Size.Width * 0.18f, -Size.Height * 0.48f),
                    new PointF(Size.Width * 0.30f, -Size.Height * 0.40f),
                    new PointF(Size.Width * 0.48f, Size.Height * 0.05f),
                    new PointF(Size.Width * 0.18f, Size.Height * 0.45f),
                    new PointF(-Size.Width * 0.35f, Size.Height * 0.38f)
                };
                g.FillPolygon(brush, points);
                g.DrawPolygon(outline, points);
                g.ResetTransform();
            }
        }
    }
}
