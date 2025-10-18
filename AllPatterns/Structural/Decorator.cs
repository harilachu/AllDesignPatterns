// Adds additional responsibilities to an object dynamically without modifying its structure
namespace Structural;

public interface IComponent
{
    string Operation();
}

public class ConcreteComponent : IComponent
{
    public string Operation() => "ConcreteComponent";
}

// This implements the interface and has a reference to a component
public abstract class Decorator : IComponent
{
    protected IComponent _component;

    protected Decorator(IComponent component)
    {
        _component = component;
    }

    public virtual string Operation() => _component.Operation();
}

public class ConcreteDecoratorA : Decorator
{
    public ConcreteDecoratorA(IComponent component) : base(component) { }

    public override string Operation() => $"ConcreteDecoratorA({_component.Operation()})";
}

public class ConcreteDecoratorB : Decorator
{
    public ConcreteDecoratorB(IComponent component) : base(component) { }

    public override string Operation() => $"ConcreteDecoratorB({_component.Operation()})";
}

// Usage
public class DecoratorClient
{
    public void Main()
    {
        IComponent component = new ConcreteComponent();
        component = new ConcreteDecoratorA(component);
        component = new ConcreteDecoratorB(component);
        Console.WriteLine(component.Operation());
    }
}