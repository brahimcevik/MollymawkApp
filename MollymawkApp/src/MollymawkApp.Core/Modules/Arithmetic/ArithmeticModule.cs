using System;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Modules.Arithmetic
{
    public class ArithmeticQuestion
    {
        public string Expression { get; set; }
        public double CorrectAnswer { get; set; }
        public string UserInput { get; set; }
        public bool IsPercentage { get; set; }
        
        public bool Validate(string input)
        {
            if (double.TryParse(input, out double val)) 
            {
                // Simple tolerance for division/percentage
                return Math.Abs(val - CorrectAnswer) < 0.01;
            }
            return false;
        }
    }

    public class ArithmeticQuestionGenerator : IQuestionGenerator<ArithmeticQuestion>
    {
        private readonly Random _random = new Random();

        public ArithmeticQuestion GenerateQuestion()
        {
            var type = _random.Next(5); // 0: Add, 1: Sub, 2: Mul, 3: Div, 4: Percent
            
            switch (type)
            {
                case 0: return GenerateAddition();
                case 1: return GenerateSubtraction();
                case 2: return GenerateMultiplication();
                case 3: return GenerateDivision();
                case 4: return GeneratePercentage();
                default: return GenerateAddition();
            }
        }

        private ArithmeticQuestion GenerateAddition()
        {
            int a = _random.Next(10, 100);
            int b = _random.Next(10, 100);
            return new ArithmeticQuestion { Expression = $"{a} + {b}", CorrectAnswer = a + b };
        }

        private ArithmeticQuestion GenerateSubtraction()
        {
            int a = _random.Next(50, 150);
            int b = _random.Next(10, a);
            return new ArithmeticQuestion { Expression = $"{a} - {b}", CorrectAnswer = a - b };
        }

        private ArithmeticQuestion GenerateMultiplication()
        {
            int a = _random.Next(2, 15);
            int b = _random.Next(10, 20);
            return new ArithmeticQuestion { Expression = $"{a} x {b}", CorrectAnswer = a * b };
        }

        private ArithmeticQuestion GenerateDivision()
        {
            // Ensure integer result
            int b = _random.Next(2, 12);
            int answer = _random.Next(2, 20);
            int a = b * answer;
            return new ArithmeticQuestion { Expression = $"{a} / {b}", CorrectAnswer = answer };
        }

        private ArithmeticQuestion GeneratePercentage()
        {
            // Easy percentages: 10, 20, 25, 50, etc.
            int[] percents = { 10, 20, 25, 50, 75 };
            int p = percents[_random.Next(percents.Length)];
            int val = _random.Next(2, 40) * 10; // multiple of 10
            
            double answer = (val * p) / 100.0;
            return new ArithmeticQuestion { Expression = $"{p}% of {val}", CorrectAnswer = answer, IsPercentage = true };
        }
    }
}
