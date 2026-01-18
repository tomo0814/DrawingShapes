using System.Drawing;

interface IShape
{
    Point Center { get; set; }
    Color Color { get; set; }
    bool IsMouseOver { get; set; }
    void Draw(Graphics g);
    bool CheckMouseOver(Point p);
    void OnLeftClick();
    void OnRightClick();
}
