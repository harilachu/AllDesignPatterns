// Allows incompatible interfaces to work together
// integrate legacy systems with new ones
// e.g. Wrapping a legacy API to match a new interface
namespace Structural;

public interface ITarget
{
    string Request();
}

public class Adaptee
{
    public string SpecificRequest()
    {
        return "Specific request";
    }
}

public class Adapter : ITarget
{
    private Adaptee _adaptee;

    public Adapter(Adaptee adaptee)
    {
        _adaptee = adaptee;
    }

    public string Request()
    {
        return $"Adapter: {_adaptee.SpecificRequest()}";
    }
}

// Usage
public class AdapterClient
{
    public void Main()
    {
        Adaptee adaptee = new Adaptee();
        ITarget target = new Adapter(adaptee);
        Console.WriteLine(target.Request());
    }
}