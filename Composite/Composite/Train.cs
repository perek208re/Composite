using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite.Composite
{
    public class Train : TrainComponent
    {
        private List<TrainComponent> items = new List<TrainComponent>();
        public Train(string name, int x, int y) : base(name, x, y) { }

        public void Add(TrainComponent component)
        {
            if (items.Count > 0)
            {
                var last = items.Last();
                component.X = last.X - component.Width - 5;
                component.Y = last.Y;
            }
            else
            {
                component.X = this.X;
                component.Y = this.Y;
            }
            items.Add(component);
        }

        public void Remove(TrainComponent component)
        {
            items.Remove(component);
        }

        public override void Draw(Graphics g)
        {

            for (int i = 0; i < items.Count; i++)
            {
                var cur = items[i];
                cur.Draw(g);

                if (i < items.Count - 1)
                {
                    var next = items[i + 1];

                    g.DrawLine(new Pen(Color.Black, 2),
                        cur.X, cur.Y + cur.Height / 2,
                        next.X + next.Width, next.Y + next.Height / 2
                    );
                }
            }
        }
        public override void Move(int dx, int dy)
        {
            X += dx; Y += dy;
            foreach (var c in items) c.Move(dx, dy);
        }

        public TrainComponent GetLastChild() => items.LastOrDefault();

    }
}
