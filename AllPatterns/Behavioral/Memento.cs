// Captures and restores object state without violating encapsulation.
// e.g. Undo operations

namespace Behavioral
{
    // The Memento class stores the internal state of the Originator object.
    public class Memento
    {
        private string _state;

        public Memento(string state)
        {
            _state = state;
        }

        public string GetState()
        {
            return _state;
        }
    }

    // The Originator class creates a memento containing a snapshot of its current internal state.
    public class Originator
    {
        private string _state;

        public void SetState(string state)
        {
            _state = state;
            System.Console.WriteLine($"Originator: Setting state to {_state}");
        }

        public Memento SaveStateToMemento()
        {
            System.Console.WriteLine("Originator: Saving to Memento.");
            return new Memento(_state);
        }

        public void GetStateFromMemento(Memento memento)
        {
            _state = memento.GetState();
            System.Console.WriteLine($"Originator: State after restoring from Memento: {_state}");
        }
    }

    // The Caretaker class is responsible for keeping the mementos.
    public class Caretaker
    {
        private List<Memento> _mementoList = new List<Memento>();

        public void Add(Memento state)
        {
            _mementoList.Add(state);
        }

        public Memento Get(int index)
        {
            return _mementoList[index];
        }
    }

    // Usage
    public class MementoClient
    {
        public void Main()
        {
            Originator originator = new Originator();
            Caretaker caretaker = new Caretaker();

            originator.SetState("State1");
            caretaker.Add(originator.SaveStateToMemento());

            originator.SetState("State2");
            caretaker.Add(originator.SaveStateToMemento());

            originator.SetState("State3");
            System.Console.WriteLine("Current State: State3");

            originator.GetStateFromMemento(caretaker.Get(0));
            originator.GetStateFromMemento(caretaker.Get(1));
        }
    }
}