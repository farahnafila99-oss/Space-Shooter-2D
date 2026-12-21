using System.Drawing;

namespace Space_Shooter_2D.Entities
{
    public class Bullet : GameObject
    {
        private int v;
        private int y;

        public bool IsEnemyBullet { get; set; }
        public int Y { get; internal set; }
        public int X { get; internal set; }

        public Bullet(float x, float y, float speedY, bool isEnemy = false) : base(x, y, 4, 14)
        {
            Velocity.Y = speedY;
            IsEnemyBullet = isEnemy;
        }

        public Bullet(int v, int y) : base(0, 0, 4, 14)
        {
            this.v = v;
            this.y = y;
        }

        public override void Update()
        {
            Position.Y += Velocity.Y;

            // Otomatis Nonaktif jika Keluar Layar
            if (Position.Y < -20 || Position.Y > 700)
            {
                IsActive = false;
            }
        }

        public override void Draw(Graphics g)
        {
            if (!IsActive) return;

            Color bulletColor = IsEnemyBullet ? Color.FromArgb(255, 0, 80) : Color.FromArgb(0, 240, 255);
            using (SolidBrush brush = new SolidBrush(bulletColor))
            {
                g.FillRectangle(brush, Position.X, Position.Y, Size.Width, Size.Height);
            }
        }
    }
}
