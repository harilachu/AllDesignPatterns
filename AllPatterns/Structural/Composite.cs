// Composes object into tree structure to represent part-whole hierarchies
// e.g. File system, UI components
namespace Structural;

public abstract class Component
{
    public abstract void Operation();
}

public class Leaf : Component
{
    public override void Operation() => Console.WriteLine("Leaf Operation");
}

public class Composite : Component
{
    private List<Component> _children = new List<Component>();

    public void Add(Component component) => _children.Add(component);
    public void Remove(Component component) => _children.Remove(component);

    //Executes operation on itself and its children
    public override void Operation()
    {
        Console.WriteLine("Composite Operation");
        foreach (var child in _children) child.Operation();
    }
}

// Usage
public class CompositeClient
{
    Composite composite = new Composite();
    composite.Add(new Leaf());
    composite.Operation(); // Outputs "Composite Operation" followed by "Leaf Operation"
}
