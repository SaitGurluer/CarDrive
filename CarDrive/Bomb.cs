using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDrive
{
    internal class Bomb
    {
        public int X;
        public int Y;

        public int dx;
        public int dy;

        public int Size = 70;

        public Image Image;

        public Bomb(Image image, int x, int y, int velX, int velY)
        {
            Image = image;
            X = x;
            Y = y;
            dx = velX;
            dy = velY;
        }

        public Rectangle GetBounds()
        {
            return new Rectangle(X, Y, Size, Size);
        }
    }
}
