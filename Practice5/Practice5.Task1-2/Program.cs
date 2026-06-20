using System.Security.Cryptography.X509Certificates;

namespace Practice5.Task1_2;

public class Program
{
    static void Main()
    {
        var employee = new Employee { Name = "Работник 1", Salary = 100500.33};
        var manager = new Manager { Name = "Менеджер 1", Salary = 200500.33};

        Console.WriteLine($"{employee.Name} зарплата {employee.Salary} с премией {employee.CalculateBonus()}");
        Console.WriteLine($"{manager.Name} зарплата {manager.Salary} с премией {manager.CalculateBonus()}");

        var manager2 = new Manager("Менеджер 2", 200500.33, 6);

        Console.WriteLine($"{manager2.Name} зарплата {manager2.Salary} с премией {manager2.CalculateBonus()}");

        Console.ReadKey();
    }
}

public class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }

    public Employee() { }

    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    public double CalculateBonus()
    {
        return Salary * 0.1;
    }
}

public class Manager : Employee
{
    public int TeamSize { get; set; }

    public Manager() { }

    public Manager(string name, double salary, int teamSize) : base(name, salary)
    {
        TeamSize = teamSize;
    }

    public new double CalculateBonus()
    {
        if (TeamSize > 5) 
            return (Salary*0.2 + (Salary*0.2)*0.05);

        return Salary * 0.2;
    }
}

public class Contractor : Employee
{
    public double HourlyRate { get; set; }

    public Contractor(string name, double salary, double hourlyRate) :base(name, salary)
    { }

    public new double CalculateBonus(int hoursWorked)
    {
        return hoursWorked * HourlyRate;
    }
}