// Evaluates language grammar and expressions
// e.g parsing expressions like math or regex
using System.Collections.Generic;

namespace Behavioral

{
    public interface IExpression { int Interpret(Dictionary<string, int> context); }

    public class Number : IExpression
    {
        private int _number;
        public Number(int number) => _number = number;
        public int Interpret(Dictionary<string, int> context) => _number;
    }

    public class Add : IExpression
    {
        private IExpression _left, _right;
        public Add(IExpression left, IExpression right) { _left = left; _right = right; }
        public int Interpret(Dictionary<string, int> context) => _left.Interpret(context) + _right.Interpret(context);
    }

    // Usage
    public class InterpreterClient
    {
        public void Main()
        {
            // Represents the expression: 5 + 10
            IExpression expression = new Add(new Number(5), new Number(10));

            var context = new Dictionary<string, int>();
            int result = expression.Interpret(context);

            Console.WriteLine($"Result of interpretation: {result}"); // Output: 15
        }
    }
}