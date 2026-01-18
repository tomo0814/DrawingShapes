using System;
using System.Windows.Forms;

namespace DrawingShapes
{
    public partial class MainForm : Form
    {
        Shapes shapes = new Shapes();
        bool isMouseOverShape = false;
        int shapeIndex = 0;

        public MainForm()
        {
            InitializeComponent();
            Panel.GetType()
                .GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                .SetValue(Panel, true, null);

        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            isMouseOverShape = shapes.CheckMouseOver(e.Location);
            Panel.Invalidate();
        }

        private void Panel_MouseClick(object sender, MouseEventArgs e)
        {
            if (isMouseOverShape)
            {
                if (e.Button == MouseButtons.Left)
                {
                    shapes.OnLeftClick();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    shapes.OnRightClick();
                }
            }
            else
            {
                shapes.AddShape(shapeIndex, e.Location);
            }
            Panel.Invalidate();
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            shapes.DrawAllShapes(e.Graphics);
        }

        private void RButtonCircle_CheckedChanged(object sender, EventArgs e)
        {
            shapeIndex = 0;
        }

        private void ButtonTriangle_CheckedChanged(object sender, EventArgs e)
        {
            shapeIndex = 1;
        }

        private void ButtonSquare_CheckedChanged(object sender, EventArgs e)
        {
            shapeIndex = 2;
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            shapes.RemoveLast();
            Panel.Invalidate();
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            shapes.RemoveAll();
            Panel.Invalidate();
        }
    }
}
