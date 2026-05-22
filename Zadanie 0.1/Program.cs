using System;

public abstract class Shape
{
    public abstract void ReadData();
    public abstract void ProcessData();
    public abstract void ShowResults();

    protected double ValidInput(string msg)
    {
        double value;
        while (true)
        {
            Console.Write(msg);
            if (double.TryParse(Console.ReadLine(), out value) && value > 0)
            {
                return value;
            }
            Console.WriteLine(">0");
        }
    }
}

public class Ellipse : Shape
{
    protected double a;
    protected double b;
    protected double area;
    protected double perimeter;

    public override void ReadData()
    {
        a = ValidInput("Podaj długość półosi a: ");
        b = ValidInput("Podaj długość półosi b: ");
    }

    public override void ProcessData()
    {
        area = Math.PI * a * b;
        double h = Math.Pow((a - b) / (a + b), 2);
        perimeter = Math.PI * (a + b) * (1 + (3 * h) / (10 + Math.Sqrt(4 - 3 * h)));
    }

    public override void ShowResults()
    {
        Console.WriteLine("\nWyniki:");
        Console.WriteLine($"Polos a: {a:F2}");
        Console.WriteLine($"Polos b: {b:F2}");
        Console.WriteLine($"Pole: {area:F2}");
        Console.WriteLine($"Obwod: {perimeter:F2}");
    }
}

public class Circle : Ellipse
    {
    public override void ReadData()
    {
        Console.WriteLine("\nWprowadzanie danych dla koła");
        double r = ValidInput("Podaj promień koła r: ");
        a = r;
        b = r;
    }
    public override void ShowResults()
    {
        Console.WriteLine("\nWyniki dla Koła:");
        Console.WriteLine($"Promien r: {a:F2}");
        Console.WriteLine($"Pole powierzchni: {area:F2}");
        Console.WriteLine($"Obwod: {perimeter:F2}");
    }
}

class Program
{
    static void Main()
    {
        Shape shape;
        Console.WriteLine("Wybierz kształt:");
        Console.WriteLine("1. Elipsa");
        Console.WriteLine("2. Koło");
        Console.Write("Twój wybór: ");
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                shape = new Ellipse();
                break;
            case "2":
                shape = new Circle();
                break;
            default:
                Console.WriteLine("Nieprawidłowy wybór. Domyślnie ustawiono Elipsę.");
                shape = new Ellipse();
                break;
        }
        shape.ReadData();
        shape.ProcessData();
        shape.ShowResults();
    }
}