using System;
using System.Drawing;
using System.Drawing.Drawing2D;

class Triangle : IShape
{
    public PointF[] Points;

    public Point Center { get; set; }
    public Color Color { get; set; }
    public bool IsMouseOver { get; set; }

    public Triangle(Point center, int size, Color color)
    {
        Center = center;
        Color = color;
        float height = (float)(Math.Sqrt(3) / 2 * size);
        Points = new PointF[]
        {
            new PointF(center.X, center.Y - (2f / 3f) * height),
            new PointF(center.X - (size / 2f), center.Y + (1f / 3f) * height),
            new PointF(center.X + (size / 2f), center.Y + (1f / 3f) * height)
        };
    }

    public void Draw(Graphics g)
    {
        using (Brush brush = new SolidBrush(this.Color))
        {
            g.FillPolygon(brush, Points);
            if (IsMouseOver)
            {
                g.DrawPolygon(Shapes.highlightColor, Points);
            }
        }
    }

    public bool CheckMouseOver(Point p)
    {
        using (GraphicsPath path = new GraphicsPath())
        {
            path.AddPolygon(Points);
            return path.IsVisible(p);
        }
    }

    public void OnLeftClick()
    {
        if (!IsMouseOver) return;
        // 「左クリック」されました。とメッセージボックスを表示
        System.Windows.Forms.MessageBox.Show("「左クリック」されました。");
    }

    public void OnRightClick()
    {
        if (!IsMouseOver) return;
        // 「右クリック」されました。とメッセージボックスを表示
        System.Windows.Forms.MessageBox.Show("「右クリック」されました。");
    }
}
