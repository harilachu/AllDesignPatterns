// Centralizes communication between objects to reduce dependencies.

namespace Behavioral
{
    public class Mediator
    {
        private List<Colleague> _colleagues = new List<Colleague>();

        public void Register(Colleague colleague)
        {
            if (!_colleagues.Contains(colleague))
            {
                _colleagues.Add(colleague);
                colleague.SetMediator(this);
            }
        }

        public void Send(string message, Colleague sender)
        {
            foreach (var colleague in _colleagues)
            {
                if (colleague != sender)
                {
                    colleague.Receive(message);
                }
            }
        }
    }

    public abstract class Colleague
    {
        protected Mediator _mediator;

        public void SetMediator(Mediator mediator)
        {
            _mediator = mediator;
        }

        public abstract void Receive(string message);
    }

    public class ConcreteColleagueA : Colleague
    {
        public override void Receive(string message)
        {
            Console.WriteLine($"ConcreteColleagueA received: {message}");
        }

        public void Send(string message)
        {
            _mediator.Send(message, this);
        }
    }

    public class ConcreteColleagueB : Colleague
    {
        public override void Receive(string message)
        {
            Console.WriteLine($"ConcreteColleagueB received: {message}");
        }

        public void Send(string message)
        {
            _mediator.Send(message, this);
        }
    }

    // Usage
    public class MediatorClient
    {
        public void Main()
        {
            Mediator mediator = new Mediator();

            ConcreteColleagueA colleagueA = new ConcreteColleagueA();
            ConcreteColleagueB colleagueB = new ConcreteColleagueB();

            mediator.Register(colleagueA);
            mediator.Register(colleagueB);

            colleagueA.Send("Hello from A");
            colleagueB.Send("Hello from B");
        }
    }
}