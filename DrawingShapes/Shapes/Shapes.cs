using System;
using System.Collections.Generic;
using System.Drawing;
class Shapes
{
    public static readonly Pen highlightColor = Pens.White;

    List<IShape> _Shapes = new List<IShape>();
    readonly int _MaxShapes;
    readonly int _Size;
    int _ColorIdx = 0;

    readonly List<Func<Point, int, Color, IShape>> _creators = new List<Func<Point, int, Color, IShape>>
    {
        { (p, s, c) => new Circle(p, s, c) },
        { (p, s, c) => new Triangle(p, s, c) },
        { (p, s, c) => new Square(p, s, c) }
    };

    static List<Color> _colors = new List<Color>
    {
        Color.Blue,
        Color.Red,
        Color.Yellow
    };

    static int DEFAULT_MAX_SHAPES = 10;
    static int DEFAULT_SHAPE_SIZE = 32;

    public Shapes()
    {
        _MaxShapes = DEFAULT_MAX_SHAPES;
        _Size = DEFAULT_SHAPE_SIZE;
    }

    public IReadOnlyList<IShape> Shapes => _Shapes;

    // 図形を追加する
    public void AddShape(int ShapeIdx, Point centor)
    {
        // 範囲外は何もしない
        if (ShapeIdx >= _creators.Count) return;

        // 最大数に達している場合は、先頭を削除
        if (_Shapes.Count == _MaxShapes)
        {
            _Shapes.RemoveAt(0);
        }
        // 図形を追加
        _Shapes.Add(_creators[ShapeIdx](centor, _Size, _colors[_ColorIdx++]));
        if (_ColorIdx >= _colors.Count) _ColorIdx = 0;
    }

    public void RemoveLast()
    {
        if (_Shapes.Count > 0)
        {
            _Shapes.RemoveAt(_Shapes.Count - 1);
        }
    }

    public void RemoveAll()
    {
        _Shapes.Clear();
    }

    public void DrawAllShapes(Graphics g)
    {
        foreach (var shape in _Shapes)
        {
            shape.Draw(g);
        }
    }

    public bool CheckMouseOver(Point p)
    {
        bool isMuouseOver = false;

        for (int i = _Shapes.Count - 1; i >= 0; i--)
        {
            var shape = _Shapes[i];
            if (isMuouseOver)
            {
                shape.IsMouseOver = false;
            }
            else
            {
                shape.IsMouseOver = shape.CheckMouseOver(p);
                if (shape.IsMouseOver)
                {
                    isMuouseOver = true;
                }
            }
        }

        return isMuouseOver;
    }

    public void OnLeftClick()
    {
        foreach (var shape in _Shapes)
        {
            shape.OnLeftClick();
        }
    }

    public void OnRightClick()
    {
        foreach (var shape in _Shapes)
        {
            shape.OnRightClick();
        }
    }

    public static Color GetNextColor(Color CurrentColor)
    {
        // 次の色にする
        var idx = _colors.IndexOf(CurrentColor);
        return idx == (_colors.Count - 1) ? _colors[0] : _colors[idx + 1];
    }

    public static Color GetPreviousColor(Color CurrentColor)
    {
        // 前の色にする
        var idx = _colors.IndexOf(CurrentColor);
        return idx == 0 ? _colors[_colors.Count - 1] : _colors[idx - 1];
    }

}

