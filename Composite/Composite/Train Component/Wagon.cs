using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite.Composite.Train_Component
{
    public class Wagon : TrainComponent
    {
        public Wagon(string name) : base(name, 0, 0) { }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.SteelBlue, X, Y, Width, Height);
            g.DrawRectangle(Pens.Black, X, Y, Width, Height);
            g.DrawString(Name, SystemFonts.DefaultFont, Brushes.White, X + 5, Y + 15);
            //Колеса
            g.FillEllipse(Brushes.Black, X + 5, Y + Height - 5, 10, 10);
            g.FillEllipse(Brushes.Black, X + Width - 15, Y + Height - 5, 10, 10);
        }

        public override void Move(int dx, int dy)
        {
            X += dx; Y += dy;
        }
    }
}
