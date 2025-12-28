using System;
using System.Collections.Generic;
using System.Linq;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Modules.Sequence
{
    public class NumberSequenceQuestionGenerator : IQuestionGenerator<NumberSequenceQuestion>
    {
        private readonly Random _random = new Random();

        public NumberSequenceQuestion GenerateQuestion()
        {
            // 6 to 10 numbers
            int count = _random.Next(6, 11);
            var numbers = new List<int>();
            
            // Random numbers between 10 and 99 (2 digits for now to keep it standard)
            for (int i = 0; i < count; i++)
            {
                int n;
                do { n = _random.Next(10, 100); } while(numbers.Contains(n)); // Unique numbers
                numbers.Add(n);
            }

            var type = (SequenceTaskType)_random.Next(4);
            var sorted = numbers.OrderBy(x => x).ToList();
            
            int correctAnswer = 0;
            switch(type)
            {
                case SequenceTaskType.FindSmallest: 
                    correctAnswer = sorted[0]; 
                    break;
                case SequenceTaskType.FindLargest: 
                    correctAnswer = sorted.Last(); 
                    break;
                case SequenceTaskType.FindSecondSmallest: 
                    correctAnswer = sorted[1]; 
                    break;
                case SequenceTaskType.FindSecondLargest: 
                    correctAnswer = sorted[sorted.Count - 2]; 
                    break;
            }

            return new NumberSequenceQuestion
            {
                Numbers = numbers,
                TaskType = type,
                CorrectAnswer = correctAnswer
            };
        }
    }
}
