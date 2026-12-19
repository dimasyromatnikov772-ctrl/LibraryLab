namespace Interfaces;

public interface IMovable
{
    void Move(int x, int y);
}

public class Point(int x, int y) : IMovable
{
    public int X { get; private set; } = x;
    public int Y { get; private set; } = y;

    public void Move(int x, int y)
    {
        X += x;
        Y += y;
    }
}

public interface IDrawable
{
    void Draw();
}

public interface IShape
{
    double GetArea();
    double GetPerimeter();
}

public interface I3DShape : IShape
{
    double GetVolume();
}

public class Circle(double radius) : IDrawable, IShape
{
    public void Draw() =>
        Console.WriteLine($"○ Круг, радиус {radius}");
    public double GetArea() => Math.PI * radius * radius;
    public double GetPerimeter() => 2 * Math.PI * radius;
}

public class Rectangle(double a, double b) : IDrawable, IShape
{
    public void Draw() =>
        Console.WriteLine($"▭ Прямоугольник {a} × {b}");
    public double GetArea() => a * b;
    public double GetPerimeter() => 2 * (a + b);
}

public class Cube(double edge) : I3DShape
{
    public double GetArea() => 6 * edge * edge;
    // Для куба возвращаем суммарную длину двенадцати рёбер.
    public double GetPerimeter() => 12 * edge;
    public double GetVolume() => edge * edge * edge;
}
