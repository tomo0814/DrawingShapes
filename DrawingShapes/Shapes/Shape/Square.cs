using System.Drawing;

class Square : IShape
{
    public Rectangle Rect;
    public Point Center { get; set; }
    public Color Color { get; set; }
    public bool IsMouseOver { get; set; }

    public Square(Point center, int size, Color color)
    {
        this.Center = center;
        this.Color = color;
        this.Rect = new Rectangle(
            center.X - size / 2,
            center.Y - size / 2,
            size,
            size);
    }

    public void Draw(Graphics g)
    {
        using (Brush brush = new SolidBrush(this.Color))
        {
            g.FillRectangle(brush, Rect);
            if (IsMouseOver)
            {
                g.DrawRectangle(Shapes.highlightColor, Rect);
            }
        }
    }

    public bool CheckMouseOver(Point p)
    {
        return Rect.Contains(p);
    }

    public void OnLeftClick()
    {
        if (!IsMouseOver) return;
        // 次の色にする
        this.Color = Shapes.GetNextColor(this.Color);
    }

    public void OnRightClick()
    {
        if (!IsMouseOver) return;
        // 前の色にする
        this.Color = Shapes.GetPreviousColor(this.Color);
    }
}

