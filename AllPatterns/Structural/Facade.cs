// Provides a simplified interface to a complex subsystem
namespace Structural;

public class SubsystemA { public void MethodA() => Console.WriteLine("Subsystem A"); }
public class SubsystemB { public void MethodB() => Console.WriteLine("Subsystem B"); }

public class Facade
{
    private SubsystemA _a = new SubsystemA();
    private SubsystemB _b = new SubsystemB();

    public void Operation()
    {
        _a.MethodA();
        _b.MethodB();
    }
}

// Usage
public class FacadeClient
{
    public void Main()
    {
        Facade facade = new Facade();
        facade.Operation();
    }
}