namespace Creational;

public abstract class Product
{
    public abstract string Operation();
}

public class ConcreteProductA : Product
{
    public override string Operation()
    {
        return "Result of ConcreteProductA";
    }
}
public class ConcreteProductB : Product
{
    public override string Operation()
    {
        return "Result of ConcreteProductB";
    }
}

// Object creation is determined at runtime
// Delegated to a method in a creator class
public class Creator
{
    public virtual Product FactoryMethod(string type)
    {
        if (type == "A")
        {
            return new ConcreteProductA();
        }
        else if (type == "B")
        {
            return new ConcreteProductB();
        }
        throw new ArgumentException("Unknown product type");
    }
}

// Usage

public class Client
{
    public void Main()
    {
        Creator creator = new Creator();

        Product productA = creator.FactoryMethod("A");
        Console.WriteLine(productA.Operation());

        Product productB = creator.FactoryMethod("B");
        Console.WriteLine(productB.Operation());
    }
}