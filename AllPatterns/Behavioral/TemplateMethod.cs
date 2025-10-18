// Defines algorithm skeleton in superclass, with customizable steps in subclasses.
namespace Behavioral
{
    // The AbstractClass defines the template method.
    public abstract class AbstractClass
    {
        // The template method defines the skeleton of an algorithm.
        public void TemplateMethod()
        {
            Step1();
            Step2();
            Step3();
        }

        protected abstract void Step1();
        protected abstract void Step2();
        protected abstract void Step3();
    }

    // ConcreteClasses implement the steps of the template method.
    public class ConcreteClassA : AbstractClass
    {
        protected override void Step1()
        {
            System.Console.WriteLine("ConcreteClassA: Step1");
        }

        protected override void Step2()
        {
            System.Console.WriteLine("ConcreteClassA: Step2");
        }

        protected override void Step3()
        {
            System.Console.WriteLine("ConcreteClassA: Step3");
        }
    }

    public class ConcreteClassB : AbstractClass
    {
        protected override void Step1()
        {
            System.Console.WriteLine("ConcreteClassB: Step1");
        }

        protected override void Step2()
        {
            System.Console.WriteLine("ConcreteClassB: Step2");
        }

        protected override void Step3()
        {
            System.Console.WriteLine("ConcreteClassB: Step3");
        }
    }

    // Usage
    public class TemplateMethodClient
    {
        public void Main()
        {
            AbstractClass instance = new ConcreteClassA();
            instance.TemplateMethod();

            System.Console.WriteLine();

            instance = new ConcreteClassB();
            instance.TemplateMethod();
        }
    }
}