using System.Drawing;

namespace Space_Shooter_2D.Entities
{
    public class HealthPickup : GameObject
    {
        public int HealAmount { get; private set; }

        public HealthPickup(float x, float y, float speed, int healAmount = 25)
            : base(x, y, 24, 24)
        {
            Velocity = new PointF(0, speed);
            HealAmount = healAmount;
        }

        public override void Update()
        {
            Position.Y += Velocity.Y;
            Position.X += (float)System.Math.Sin(Position.Y / 18f) * 0.35f;

            if (Position.Y > 700)
                IsActive = false;
        }

        public override void Draw(Graphics g)
        {
            if (!IsActive) return;

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(45, 80, 255, 150)))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(235, 40, 220, 130)))
            using (Pen outline = new Pen(Color.White, 2))
            {
                g.FillEllipse(glow, Position.X - 5, Position.Y - 5, Size.Width + 10, Size.Height + 10);
                g.FillEllipse(fill, Position.X, Position.Y, Size.Width, Size.Height);
                g.DrawEllipse(outline, Position.X, Position.Y, Size.Width, Size.Height);
                g.FillRectangle(Brushes.White, Position.X + 10, Position.Y + 4, 4, 16);
                g.FillRectangle(Brushes.White, Position.X + 4, Position.Y + 10, 16, 4);
            }
        }
    }
}
