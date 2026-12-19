using System.Globalization;
using Interfaces;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var point = new Point(1, 2);
IMovable movable = point;
movable.Move(3, -1);
Console.WriteLine($"Точка (1, 2) → ({point.X}, {point.Y})");
var circle = new Circle(3);
var rectangle = new Rectangle(4, 5);
DrawAll(new List<IDrawable> { circle, rectangle });
PrintShapeInfo(circle);
PrintShapeInfo(rectangle);
I3DShape cube = new Cube(2);
PrintShapeInfo(cube);
Console.WriteLine($"Объём куба = {cube.GetVolume()}");

Interfaces.Before.IDevice oldPrinter = new Interfaces.Before.Printer();
Interfaces.Before.IDevice oldScanner = new Interfaces.Before.Scanner();
oldPrinter.Scan();
oldScanner.Print();
IPrinter printer = new Printer();
IScanner scanner = new Scanner();
printer.Print();
scanner.Scan();
var mfp = new MultifunctionDevice();
mfp.Print();
mfp.Scan();
mfp.Fax();

ProcessPayment(new CreditCard(), 350m);
ProcessPayment(new Cash(), 120m);
DoWork(new ConsoleLogger());
const string path = "work.log";
DoWork(new FileLogger(path));
Console.WriteLine($"work.log → {File.ReadLines(path).Last()}");

static void DrawAll(List<IDrawable> shapes)
{
    foreach (var shape in shapes) shape.Draw();
}

static void PrintShapeInfo(IShape shape)
{
    string name = shape.GetType().Name;
    double area = shape.GetArea();
    double length = shape.GetPerimeter();
    Console.WriteLine($"{name}  S = {area:F2}  P = {length:F2}");
}

static void ProcessPayment(IPayable method, decimal amount)
{
    method.Pay(amount);
}

static void DoWork(ILogger logger)
{
    logger.Log("Обработка завершена");
}
