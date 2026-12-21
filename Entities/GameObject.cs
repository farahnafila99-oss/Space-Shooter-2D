using System.Drawing;

namespace Space_Shooter_2D.Entities
{
    public abstract class GameObject
    {
        public PointF Position;
        public SizeF Size;
        public PointF Velocity;
        public bool IsActive { get; set; } = true;

        public GameObject(float x, float y, float width, float height)
        {
            Position = new PointF(x, y);
            Size = new SizeF(width, height);
            Velocity = new PointF(0, 0);
        }

        // Bounding Box untuk Deteksi Benturan (Collision Detection)
        public virtual RectangleF GetBounds()
        {
            return new RectangleF(Position.X, Position.Y, Size.Width, Size.Height);
        }

        // Method Wajib yang Harus Di-override oleh Class Turunan
        public abstract void Update();
        public abstract void Draw(Graphics g);

        // Helper Method Cek Tabrakan Antar Objek
        public bool CollidesWith(GameObject other)
        {
            if (!this.IsActive || !other.IsActive) return false;
            return this.GetBounds().IntersectsWith(other.GetBounds());
        }
    }
}