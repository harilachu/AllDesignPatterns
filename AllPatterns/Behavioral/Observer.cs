// Notifying changes to dependents
// e.g. Event listeners in GUIs

namespace Behavioral
{
    using System;
    using System.Collections.Generic;

    // The Subject interface declares a set of methods for managing subscribers.
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    // The Observer interface declares the update method, used by subjects.
    public interface IObserver
    {
        void Update(string message);
    }

    // The Subject owns some important state and notifies observers when the state changes.
    public class Subject : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _state;

        public string State
        {
            get { return _state; }
            set
            {
                _state = value;
                Notify();
            }
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_state);
            }
        }
    }

    // Concrete Observers react to the updates issued by the Subject they had been attached to.
    public class ConcreteObserverA : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"ConcreteObserverA received update: {message}");
        }
    }

    public class ConcreteObserverB : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"ConcreteObserverB received update: {message}");
        }
    }

    // Usage
    public class ObserverClient
    {
        public void Main()
        {
            Subject subject = new Subject();

            ConcreteObserverA observerA = new ConcreteObserverA();
            ConcreteObserverB observerB = new ConcreteObserverB();

            subject.Attach(observerA);
            subject.Attach(observerB);

            subject.State = "State 1";
            subject.State = "State 2";

            subject.Detach(observerA);

            subject.State = "State 3";
        }
    }
}