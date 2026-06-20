namespace Practice5.Task3;

public class Program
{
    static void Main()
    {
        var dog = new Dog("dog", 10);
        var cat = new Cat("cat", 11);
        var parrot = new Parrot("parrot", 3);

        dog.MakeSound();
        cat.MakeSound();
        parrot.MakeSound("qwerty");

        var eagle = new Eagle();

        var flyable = new List<IFlyable>();

        flyable.Add(eagle);
        flyable.Add(parrot);

        foreach (IFlyable item in flyable)
            item.Fly();

        Console.ReadKey();
    }
}

public interface IFlyable
{
    public void Fly();
}

public class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic animal sound");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} at {Age} is eating");
    }

    public void Sleep()
    {
        Console.WriteLine($"{Name} at {Age} is sleeping");
    }
}

public class Dog : Animal
{
    public Dog (string name, int age) : base(name, age)
    {
        Console.WriteLine("Animal 'dog' is created");
    }

    public override void MakeSound()
    {
        Console.WriteLine("Woof!");
    }
}

public class Cat : Animal
{
    public Cat(string name, int age) : base(name, age)
    {
        Console.WriteLine("Animal 'cat' is created");
    }

    public override void MakeSound()
    {
        Console.WriteLine("Meow!");
    }
}

public class Parrot : Animal, IFlyable
{
    public string Color { get; set; }

    public Parrot(string name, int age) : base(name, age)
    {
        Console.WriteLine("Animal 'parrot' is created");
    }

    public new void MakeSound()
    {
        Console.WriteLine($"Parrot is talking");

    }

    public void MakeSound(string words)
    {
        if (string.IsNullOrEmpty(words))
        {
            Console.WriteLine("Parrot is talking");
        }
        else
        {
            Console.WriteLine(words);
        }
    }

    public void Fly()
    {
        Console.WriteLine("Parrot is flying");
    }
}

public class Eagle : IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Eagle is soaring high");
    }
}