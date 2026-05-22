using System;
public class Employee
{
    public string Name { get; set; }
    public string Position { get; set; }
    public Employee(string name, string position)
    {
        Name = name;
        Position = position;
    }
    public virtual void CalculateSalary()
    {
        Console.WriteLine($"{Name} ({Position}): Obliczanie wynagrodzenia");
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Pracownik: {Name}, Stanowisko: {Position}");
    }
}
public class FullTimeEmployee : Employee
{
    private double monthlySalary;

    public FullTimeEmployee(string name, string position, double salary)
        : base(name, position)
    {
        monthlySalary = salary;
    }

    public override void CalculateSalary()
    {
        Console.WriteLine($"{Name}: Wynagrodzenie miesięczne wynosi {monthlySalary:C}");
    }
}
public class ContractEmployee : Employee
{
    private double hourlyRate;
    private int hoursWorked;

    public ContractEmployee(string name, string position, double rate, int hours)
        : base(name, position)
    {
        hourlyRate = rate;
        hoursWorked = hours;
    }

    public override void CalculateSalary()
    {
        double total = hourlyRate * hoursWorked;
        Console.WriteLine($"\n{Name}: Wynagrodzenie B2B ({hoursWorked}h) wynosi {total:C}");
    }
}public class Intern : Employee
{
    public Intern(string name, string position) : base(name, position) { }

    public override void CalculateSalary()
    {
        Console.WriteLine($"\n{Name}: Stypendium stażowe wynosi 2500,00 zł");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine("-> Status: Okres próbny / Staż");
    }
}
class Program
{
    static void Main()
    {
        List<Employee> hrSystem = new List<Employee>();

        hrSystem.Add(new FullTimeEmployee("Jan Kowalski", "Starszy Lakiernik", 15000));
        hrSystem.Add(new ContractEmployee("Anna Nowak", "Lakiernik", 120, 160));
        hrSystem.Add(new Intern("Marek Kwiatkowski", "Pomocnik Lakiernika"));

        Console.WriteLine("SYSTEM ZARZĄDZANIA HR\n");

        foreach (var emp in hrSystem)
        {
            emp.ShowInfo();     
            emp.CalculateSalary();
            Console.WriteLine("===");
        }

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zamknąć...");
        Console.ReadKey();
    }
}
