// Provides a surrogate or placeholder for another object to control access to it
namespace Structural;

public interface ISubject
{
    void Request();
}

public class RealSubject : ISubject
{
    public void Request() => Console.WriteLine("RealSubject: Handling Request");
}

public class Proxy : ISubject
{
    private RealSubject _realSubject;

    public void Request()
    {
        if (_realSubject == null)
        {
            _realSubject = new RealSubject();
        }
        _realSubject.Request();
    }
}

// Usage
public class ProxyClient
{
    public void Main()
    {
        ISubject subject = new Proxy();
        subject.Request(); // Lazy loaded RealSubject
    }
}
