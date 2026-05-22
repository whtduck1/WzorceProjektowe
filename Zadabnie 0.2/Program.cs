public class Vehicles
{
    protected string name;
    protected string manufacturer;
    protected string id;
    protected int mileage;
    protected int years;
    public void Read()
    {
        Console.WriteLine("Wprowadzanie danych pojazdu");
        Console.Write("Producent: ");
        manufacturer = Console.ReadLine();
        Console.Write("Nazwa: ");
        name = Console.ReadLine();
        Console.Write("Nr rejestracyjny: ");
        id = Console.ReadLine();

        Console.Write("Przebieg: ");
        int.TryParse(Console.ReadLine(), out mileage);

        Console.Write("Wiek (w latach): ");
        int.TryParse(Console.ReadLine(), out years);
    }

    public void Show()
    {
        Console.WriteLine("\nDane pojazdu");
        Console.WriteLine($"Producent: {manufacturer}");
        Console.WriteLine($"Model: {name}");
        Console.WriteLine($"Nr Rejestracyjny: {id}");
        Console.WriteLine($"Przebieg: {mileage} km");
        Console.WriteLine($"Wiek: {years} lat(a)");
    }
}
public class Cars : Vehicles
{
    private string engine;
    private string color;

    public void Read1()
    {
        Read();
        Console.Write("Pojemnosc silnika: ");
        engine = Console.ReadLine();
        Console.Write("Kolor: ");
        color = Console.ReadLine();
    }
    public void Show1()
    {
        Show();
        Console.WriteLine($"Silnik: {engine}");
        Console.WriteLine($"Kolor: {color}");
    }
}

class Program
{
    static void Main()
    {
        Cars myCar = new Cars();
        myCar.Read1();
        myCar.Show1();
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}