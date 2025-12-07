using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite.Composite.Train_Component
{
    public class Locomotive : TrainComponent
    {
        public Locomotive(string name, int x, int y) : base(name, x, y) { }

        public override void Draw(Graphics g)
        {

            Brush b = new SolidBrush(Color.DarkRed);
            g.FillRectangle(b, X, Y, Width, Height);

            g.FillRectangle(Brushes.Black, X + 10, Y - 10, 10, 10);
            g.DrawRectangle(Pens.Black, X, Y, Width, Height);
            g.DrawString(Name, SystemFonts.DefaultFont, Brushes.White, X + 2, Y + 10);

            g.FillEllipse(Brushes.Black, X + 5, Y + Height - 5, 10, 10);
            g.FillEllipse(Brushes.Black, X + Width - 15, Y + Height - 5, 10, 10);
        }

        public override void Move(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }
    }
}
