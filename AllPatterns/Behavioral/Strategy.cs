// Defines a family of algorithms, selectable at runtime.

namespace Behavioral
{
    // The Strategy interface declares operations common to all supported versions
    // of some algorithm.
    public interface IStrategy
    {
        string DoAlgorithm(string data);
    }

    // Concrete Strategies implement the algorithm while following the base Strategy
    // interface. The interface makes them interchangeable in the Context.
    public class ConcreteStrategyA : IStrategy
    {
        public string DoAlgorithm(string data)
        {
            return data.ToUpper();
        }
    }

    public class ConcreteStrategyB : IStrategy
    {
        public string DoAlgorithm(string data)
        {
            char[] charArray = data.ToCharArray();
            System.Array.Reverse(charArray);
            return new string(charArray);
        }
    }

    // The Context defines the interface of interest to clients.
    public class Context
    {
        private IStrategy _strategy;

        // Usually, the Context accepts a strategy through the constructor, but
        // also provides a setter to change it at runtime.
        public Context(IStrategy strategy)
        {
            this._strategy = strategy;
        }

        public void SetStrategy(IStrategy strategy)
        {
            this._strategy = strategy;
        }

        public string ExecuteStrategy(string data)
        {
            return _strategy.DoAlgorithm(data);
        }
    }
}
    /*
    class Program
    {
        static void Main(string[] args)
        {
            // The client code picks a concrete strategy and passes it to the context.
            // The client should be aware of the differences between strategies in order
            // to make the right choice.
            Context context = new Context(new ConcreteStrategyA());
            System.Console.WriteLine("Client: Strategy is set to normal sorting.");
            System.Console.WriteLine(context.ExecuteStrategy("Hello World!"));

            System.Console.WriteLine();

            System.Console.WriteLine("Client: Strategy is set to reverse sorting.");
            context.SetStrategy(new ConcreteStrategyB());
            System.Console.WriteLine(context.ExecuteStrategy("Hello World!"));
        }
    }
    */
