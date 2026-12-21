using System;
using System.Drawing;
using System.Windows.Forms;

namespace Space_Shooter_2D.Entities
{
    public class PlayerShip : GameObject
    {
        public int Health { get; set; } = 100;
        public int MaxHealth { get; set; } = 100;
        public float Speed { get; set; } = 7.0f;
        public int X { get; internal set; }
        public int Y { get; internal set; }

        // Objek Gambar Sprite Pemain
        private Image spriteImage;

        public PlayerShip(float x, float y) : base(x, y, 48, 48)
        {
            LoadSprite();
        }

        public PlayerShip() : base(0, 0, 48, 48)
        {
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = System.IO.Path.Combine(Application.StartupPath, "Assets", "player_ship.png");
            if (System.IO.File.Exists(spritePath))
            {
                spriteImage = Image.FromFile(spritePath);
            }
        }

        public override void Update()
        {
            Position.X += Velocity.X;
            Position.Y += Velocity.Y;
        }

        public void Move(float moveX, float moveY, Size bounds)
        {
            Position.X += moveX * Speed;
            Position.Y += moveY * Speed;

            // Clamping Boundary
            Position.X = Math.Max(0, Math.Min(bounds.Width - Size.Width, Position.X));
            Position.Y = Math.Max(0, Math.Min(bounds.Height - Size.Height, Position.Y));
        }

        public override void Draw(Graphics g)
        {
            if (!IsActive) return;

            if (spriteImage != null)
            {
                // Gambar menggunakan Sprite PNG
                g.DrawImage(spriteImage, Position.X, Position.Y, Size.Width, Size.Height);
            }
            else
            {
                // Fallback ke Vektor Cyan jika file gambar tidak ditemukan
                using (SolidBrush shipBrush = new SolidBrush(Color.FromArgb(0, 240, 255)))
                {
                    g.FillRectangle(shipBrush, Position.X, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}
