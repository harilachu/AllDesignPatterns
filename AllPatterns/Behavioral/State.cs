// Changes object behavior when its state changes.
// The object will appear to change its class.

namespace Behavioral
{
    // The State interface declares methods that all Concrete State should implement.
    public interface State
    {
        void Handle(Context context);
    }

    // Concrete States implement various behaviors, associated with a state of the Context.
    public class ConcreteStateA : State
    {
        public void Handle(Context context)
        {
            System.Console.WriteLine("ConcreteStateA handles request and changes state to ConcreteStateB.");
            context.State = new ConcreteStateB();
        }
    }

    public class ConcreteStateB : State
    {
        public void Handle(Context context)
        {
            System.Console.WriteLine("ConcreteStateB handles request and changes state to ConcreteStateA.");
            context.State = new ConcreteStateA();
        }
    }

    // The Context defines the interface of interest to clients. It also maintains a
    // reference to an instance of a State subclass, which represents the current state
    // of the Context.
    public class Context
    {
        private State _state;

        public Context(State state)
        {
            this.TransitionTo(state);
        }

        public State State
        {
            get { return _state; }
            set { this.TransitionTo(value); }
        }

        public void TransitionTo(State state)
        {
            System.Console.WriteLine($"Context: Transition to {state.GetType().Name}.");
            _state = state;
        }

        public void Request()
        {
            _state.Handle(this);
        }
    }

    // Usage
    public class StateClient
    {
        public void Main()
        {
            // The client code.
            var context = new Context(new ConcreteStateA());

            context.Request();
            context.Request();
            context.Request();
            context.Request();
        }
    }
}