using System.Drawing;
using System.Windows.Forms;

namespace Space_Shooter_2D.Entities
{
    public class EnemyShip : GameObject
    {
        public int Health { get; set; } = 20;
        public float Speed { get; set; } = 2.5f;
        public int Y { get; internal set; }
        public int X { get; internal set; }

        private Image spriteImage;

        public EnemyShip(float x, float y) : base(x, y, 40, 40)
        {
            Velocity.Y = Speed;
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = System.IO.Path.Combine(Application.StartupPath, "Assets", "enemy_ship.png");
            if (System.IO.File.Exists(spritePath))
            {
                spriteImage = Image.FromFile(spritePath);
            }
        }

        public override void Update()
        {
            Position.Y += Velocity.Y;

            if (Position.Y > 650)
            {
                IsActive = false;
            }
        }

        public override void Draw(Graphics g)
        {
            if (!IsActive) return;

            if (spriteImage != null)
            {
                g.DrawImage(spriteImage, Position.X, Position.Y, Size.Width, Size.Height);
            }
            else
            {
                // Fallback ke Vektor Magenta jika file gambar tidak ditemukan
                using (SolidBrush enemyBrush = new SolidBrush(Color.FromArgb(255, 0, 127)))
                {
                    g.FillEllipse(enemyBrush, Position.X, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}
