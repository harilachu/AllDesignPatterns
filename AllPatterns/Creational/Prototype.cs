namespace Creational;

// Creation of object is expensive
// Cloning an existing object is cheaper
public class Prototype : ICloneable
{
    public string Name { get; set; }
    public int Value { get; set; }

    public object Clone()
    {
        return this.MemberwiseClone();
    }
}

//Usage
public class PrototypeClient
{
    public void Main()
    {
        Prototype original = new Prototype { Name = "Original", Value = 42 };
        Prototype clone = (Prototype)original.Clone();

        Console.WriteLine($"Original: Name={original.Name}, Value={original.Value}");
        Console.WriteLine($"Clone: Name={clone.Name}, Value={clone.Value}");
    }
}