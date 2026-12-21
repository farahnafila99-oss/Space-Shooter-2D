using System;
using System.Collections.Generic;
using System.Drawing;

namespace Space_Shooter_2D.Visuals
{
    public class Starfield
    {
        private readonly int width;
        private readonly int height;
        private readonly Random random = new Random();
        private readonly List<Star> stars = new List<Star>();

        private class Star
        {
            public float X;
            public float Y;
            public float Speed;
            public float Size;
            public int Alpha;
        }

        public Starfield(int width, int height, int count)
        {
            this.width = width;
            this.height = height;

            for (int i = 0; i < count; i++)
                stars.Add(CreateStar(random.Next(0, width), random.Next(0, height)));
        }

        private Star CreateStar(float x, float y)
        {
            return new Star
            {
                X = x,
                Y = y,
                Speed = (float)(random.NextDouble() * 2.4 + 0.5),
                Size = (float)(random.NextDouble() * 2.5 + 0.7),
                Alpha = random.Next(100, 240)
            };
        }

        public void Update()
        {
            foreach (Star star in stars)
            {
                star.Y += star.Speed;
                if (star.Y > height)
                {
                    Star replacement = CreateStar(random.Next(0, width), -3);
                    star.X = replacement.X;
                    star.Y = replacement.Y;
                    star.Speed = replacement.Speed;
                    star.Size = replacement.Size;
                    star.Alpha = replacement.Alpha;
                }
            }
        }

        public void Draw(Graphics g)
        {
            g.Clear(Color.FromArgb(7, 10, 28));
            using (SolidBrush nebula = new SolidBrush(Color.FromArgb(25, 30, 50, 105)))
                g.FillEllipse(nebula, width / 2 - 260, height / 2 - 180, 520, 360);

            foreach (Star star in stars)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(star.Alpha, 170, 220, 255)))
                    g.FillEllipse(brush, star.X, star.Y, star.Size, star.Size);
            }
        }
    }
}
