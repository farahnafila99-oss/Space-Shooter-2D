using System;
using System.Drawing;
using System.Linq.Expressions;


namespace Space_Shooter_2D.Entities
{
    public class Player
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Speed { get; set; }
        public int Health { get; set; }
        public Image PlayerSprite { get; set; }

        public Player(int startX, int startY)
        {
            X = startX;
            Y = startY;
            Speed = 8;
            Health = 100;


            try
            {
                PlayerSprite = Image.FromFile("Assets/player.png");
            }
            catch (Exception)
            {
                Bitmap bmp = new Bitmap(50, 50);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Red);
                }
                PlayerSprite = bmp;
            }

        }





    }
}