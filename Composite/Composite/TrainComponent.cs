using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite.Composite
{
    public abstract class TrainComponent
    {
        public string Name { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; } = 60;
        public int Height { get; set; } = 40;

        public TrainComponent(string name, int x, int y)
        {
            Name = name;
            X = x;
            Y = y;
        }

        public abstract void Draw(Graphics g);
        public abstract void Move(int dx, int dy);

    }
}
