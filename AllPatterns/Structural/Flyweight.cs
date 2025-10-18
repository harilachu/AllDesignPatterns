// Reduces memory usage by sharing common parts of object state among multiple objects
namespace Structural;

public class Flyweight
{
    private readonly string _intrinsicState;

    public Flyweight(string intrinsicState)
    {
        _intrinsicState = intrinsicState;
    }

    public void Operation(string extrinsicState)
    {
        Console.WriteLine($"Intrinsic State: {_intrinsicState}, Extrinsic State: {extrinsicState}");
    }
}

public class FlyweightFactory
{
    private readonly Dictionary<string, Flyweight> _flyweights = new Dictionary<string, Flyweight>();

    public Flyweight GetFlyweight(string key)
    {
        if (!_flyweights.ContainsKey(key))
        {
            _flyweights[key] = new Flyweight(key);
        }
        return _flyweights[key];
    }
}

// Usage
public class FlyweightClient
{
    public void Main()
    {
        FlyweightFactory factory = new FlyweightFactory();

        Flyweight flyweight1 = factory.GetFlyweight("State1");
        flyweight1.Operation("Extrinsic1");

        Flyweight flyweight2 = factory.GetFlyweight("State1");
        flyweight2.Operation("Extrinsic2");

        Flyweight flyweight3 = factory.GetFlyweight("State2");
        flyweight3.Operation("Extrinsic3");
    }
}