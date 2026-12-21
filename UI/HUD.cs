
using System;
using System.Drawing;

namespace Space_Shooter_2D.UI
{
    public class HUD
    {
        private Font titleFont = new Font("Arial", 18, FontStyle.Bold);
        private Font normalFont = new Font("Arial", 11, FontStyle.Bold);

        public void Draw(Graphics g, int health, int maxHealth,
            int score, int level, int difficulty, bool gameOver,
            int width, int height)
        {
            using (Brush white = new SolidBrush(Color.White))
            using (Brush cyan = new SolidBrush(Color.Cyan))
            using (Brush red = new SolidBrush(Color.FromArgb(255, 90, 110)))
            using (Brush panel = new SolidBrush(Color.FromArgb(150, 5, 15, 40)))
            {
                g.FillRectangle(panel, 12, 10, 290, 128);
                g.DrawString("SPACE SHOOTER 2D", titleFont, cyan, 20, 15);
                g.DrawString("SCORE: " + score, normalFont, white, 20, 50);
                g.DrawString("LEVEL: " + level, normalFont, white, 20, 76);
                g.DrawString("DIFFICULTY: " + difficulty + "/10", normalFont, white, 150, 76);

                g.DrawString("HULL", normalFont, white, 20, 104);

                g.FillRectangle(Brushes.DarkGray, 75, 107, 205, 18);

                int healthWidth = maxHealth > 0
                    ? (int)(205f * Math.Max(0, health) / maxHealth) : 0;

                g.FillRectangle(
                    health > maxHealth / 3 ? Brushes.LimeGreen : red, 75, 107, healthWidth, 18);
                g.DrawRectangle(Pens.White, 75, 107, 205, 18);
                g.DrawString(health + " / " + maxHealth, normalFont, white, 125, 106);

                using (Font hintFont = new Font("Arial", 8, FontStyle.Regular))
                using (Brush hintBrush = new SolidBrush(Color.LightGray))
                    g.DrawString("WASD / ARROWS: MOVE   SPACE: FIRE   R: RETRY", hintFont, hintBrush, 20, height - 24);

                if (gameOver)
                {
                    using (Font gameOverFont =
                        new Font("Arial", 32, FontStyle.Bold))
                    {
                        string message = "GAME OVER";
                        SizeF size = g.MeasureString(message, gameOverFont);

                        g.DrawString(message, gameOverFont, red,
                            (width - size.Width) / 2,
                            (height - size.Height) / 2);

                        g.DrawString("PRESS R TO RESTART  |  ESC TO MENU",
                            normalFont, white,
                            width / 2 - 155, height / 2 + 50);
                    }
                }
            }
        }
    }
}
