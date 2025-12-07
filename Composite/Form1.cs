using Composite.Composite.Train_Component;
using Composite.Composite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Composite
{
    public partial class Form1 : Form
    {
        private Train train;
        private int wCount = 1;
        Graphics g;
        public Form1()
        {
            InitializeComponent();
            train = new Train("Потяг", 100, 100);
            train.Add(new Locomotive("Голова", 0, 0));
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btAdd_Click(object sender, EventArgs e)
        {
            var wagon = new Wagon($"Вагон {wCount++}");
            train.Add(wagon);
            pictureBox1.Invalidate();
        }

        private void btRemove_Click(object sender, EventArgs e)
        {
            var last = train.GetLastChild();
            if (last != null && !(last is Locomotive))
            {
                train.Remove(last);
                wCount--;
            }
            pictureBox1.Invalidate();
        }

        private void btMove_Click(object sender, EventArgs e)
        {
            int step = 20;
            int w = this.ClientSize.Width;

            train.Move(step, 0);

            if (train.X > w)
            {
                int teleportDistance = -train.X;
                train.Move(teleportDistance - 50, 0);
            }
            pictureBox1.Invalidate();
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            train.Draw(e.Graphics);
        }
    }
}

