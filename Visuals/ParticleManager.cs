using System;
using System.Collections.Generic;
using System.Drawing;

namespace Space_Shooter_2D.Visuals
{
    public class ParticleManager
    {
        private readonly System.Random random = new System.Random();
        private readonly List<Particle> particles = new List<Particle>();

        private class Particle
        {
            public PointF Position;
            public PointF Velocity;
            public Color Color;
            public float Size;
            public int Life;
            public int MaxLife;
        }

        public void SpawnExplosion(PointF position, Color color, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                double angle = random.NextDouble() * Math.PI * 2;
                float speed = (float)(random.NextDouble() * 4 + 1.5);
                particles.Add(new Particle
                {
                    Position = position,
                    Velocity = new PointF((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed),
                    Color = color,
                    Size = (float)(random.NextDouble() * 4 + 2),
                    Life = random.Next(18, 38),
                    MaxLife = 38
                });
            }
        }

        public void Update()
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle particle = particles[i];
                particle.Position = new PointF(particle.Position.X + particle.Velocity.X, particle.Position.Y + particle.Velocity.Y);
                particle.Velocity = new PointF(particle.Velocity.X * 0.96f, particle.Velocity.Y * 0.96f);
                particle.Life--;
                if (particle.Life <= 0) particles.RemoveAt(i);
            }
        }

        public void Draw(Graphics g)
        {
            foreach (Particle particle in particles)
            {
                int alpha = Math.Max(0, Math.Min(255, particle.Life * 255 / particle.MaxLife));
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, particle.Color)))
                    g.FillEllipse(brush, particle.Position.X, particle.Position.Y, particle.Size, particle.Size);
            }
        }
    }
}
