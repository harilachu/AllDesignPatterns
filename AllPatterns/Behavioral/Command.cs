// Encapsulates requests as objects for parameterization, queuing, etc.
// e.g. Menu actions, GUI buttons, transactional behavior.

namespace Behavioral
{
    // The Command interface declares a method for executing a command.
    public interface Command
    {
        void Execute();
    }

    // Some commands can implement simple operations on their own.
    public class SimpleCommand : Command
    {
        private string _payload;

        public SimpleCommand(string payload)
        {
            _payload = payload;
        }

        public void Execute()
        {
            System.Console.WriteLine($"SimpleCommand: See, I can do simple things like printing ({_payload})");
        }
    }

    // However, some commands can delegate more complex operations to other objects.
    public class ComplexCommand : Command
    {
        private Receiver _receiver;

        private string _a;
        private string _b;

        public ComplexCommand(Receiver receiver, string a, string b)
        {
            _receiver = receiver;
            _a = a;
            _b = b;
        }

        public void Execute()
        {
            System.Console.WriteLine("ComplexCommand: Complex stuff should be done by a receiver object.");
            _receiver.DoSomething(_a);
            _receiver.DoSomethingElse(_b);
        }
    }

    // The Receiver classes contain some important business logic. They know how to
    // perform all kinds of operations, associated with carrying out a request.
    public class Receiver
    {
        public void DoSomething(string a)
        {
            System.Console.WriteLine($"Receiver: Working on ({a}.)");
        }

        public void DoSomethingElse(string b)
        {
            System.Console.WriteLine($"Receiver: Also working on ({b}.)");
        }
    }

    // The Invoker is associated with one or several commands. It sends a request to
    // the command.
    public class Invoker
    {
        private Command _onStart;
        private Command _onFinish;

        public void SetOnStart(Command command)
        {
            _onStart = command;
        }

        public void SetOnFinish(Command command)
        {
            _onFinish = command;
        }

        // The Invoker does not depend on concrete command or receiver classes. The
        // Invoker passes a request to a command object, which knows how to execute
        // the request.
        public void DoSomethingImportant()
        {
            System.Console.WriteLine("Invoker: Does anybody want something done before I begin?");
            if (_onStart is Command)
            {
                _onStart.Execute();
            }
            System.Console.WriteLine("Invoker: ...doing something really important...");
            System.Console.WriteLine("Invoker: Does anybody want something done after I finish?");
            if (_onFinish is Command)
            {
                _onFinish.Execute();
            }  
        }
    }
    // Usage
    public class CommandClient
    {
        public void Main()
        {
            // The client code can parameterize an invoker with any commands.
            Invoker invoker = new Invoker();
            invoker.SetOnStart(new SimpleCommand("Say Hi!"));

            Receiver receiver = new Receiver();
            invoker.SetOnFinish(new ComplexCommand(receiver, "Send email", "Save report"));

            invoker.DoSomethingImportant();
        }
    }
}