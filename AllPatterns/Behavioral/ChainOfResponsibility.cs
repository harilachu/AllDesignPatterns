// Allows multiple handlers to process a request
// decouples sender and receiver
namespace Behavioral;

public abstract class Handler
{
    protected Handler _nextHandler;

    public void SetNext(Handler nextHandler)
    {
        _nextHandler = nextHandler;
    }

    public abstract void HandleRequest(string request);
}

public class ConcreteHandlerA : Handler
{
    public override void HandleRequest(string request)
    {
        if (request == "A")
        {
            Console.WriteLine("ConcreteHandlerA handled the request.");
        }
        else if (_nextHandler != null)
        {
            _nextHandler.HandleRequest(request);
        }
    }
}
public class ConcreteHandlerB : Handler
{
    public override void HandleRequest(string request)
    {
        if (request == "B")
        {
            Console.WriteLine("ConcreteHandlerB handled the request.");
        }
        else if (_nextHandler != null)
        {
            _nextHandler.HandleRequest(request);
        }
    }
}

// Usage
public class ChainOfResponsibilityClient
{
    public void Main()
    {
        Handler handlerA = new ConcreteHandlerA();
        Handler handlerB = new ConcreteHandlerB();

        handlerA.SetNext(handlerB);

        handlerA.HandleRequest("A"); // Handled by ConcreteHandlerA
        handlerA.HandleRequest("B"); // Handled by ConcreteHandlerB
        handlerA.HandleRequest("C"); // Not handled
    }
}