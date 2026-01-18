using System.Drawing;

public class Circle : IShape
{
    readonly int Radius;
    int Magnification = 1;
    readonly int MaxMagnification = 10;

    public Point Center { get; set; }
    public Color Color { get; set; }
    public bool IsMouseOver { get; set; }

    public Circle(Point center, int size, Color color)
    {
        this.Center = center;
        this.Radius = size / 2;
        this.Color = color;
        this.IsMouseOver = false;
    }

    public void Draw(Graphics g)
    {
        var radius = this.Radius * Magnification;
        Rectangle rect = new Rectangle(
            Center.X - radius,
            Center.Y - radius,
            radius * 2,
            radius * 2);

        using (Brush brush = new SolidBrush(this.Color))
        {
            g.FillEllipse(brush, rect);
            if (IsMouseOver)
            {
                g.DrawEllipse(Shapes.highlightColor, rect);
            }
        }
    }
    public bool CheckMouseOver(Point p)
    {
        int dx = p.X - Center.X;
        int dy = p.Y - Center.Y;
        var radius = this.Radius * Magnification;
        return dx * dx + dy * dy <= radius * radius;
    }
    public void OnLeftClick()
    {
        if (!IsMouseOver) return;
        // 倍率アップ
        if (Magnification < MaxMagnification)
        {
            Magnification++;
        }
    }

    public void OnRightClick()
    {
        if (!IsMouseOver) return;
        // 倍率ダウン
        if (Magnification > 1)
        {
            Magnification--;
        }
    }
}

