using System;
using System.Collections.Generic;
using System.Linq;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Modules.Auditory
{
    /// <summary>
    /// Legacy question generator for backward compatibility.
    /// Use AdaptiveAuditoryQuestionGenerator for new implementations.
    /// </summary>
    public class AuditoryQuestionGenerator : IQuestionGenerator<AuditoryQuestion>
    {
        private readonly Random _random = new Random();

        public AuditoryQuestion GenerateQuestion()
        {
            // Generate distinct numbers to count properties of
            int count = _random.Next(5, 9); // 5 to 8 numbers
            var numbers = new List<int>();
            for(int i=0; i<count; i++)
            {
                numbers.Add(_random.Next(1, 10)); // Single digit numbers for easier auditory processing
            }

            var type = _random.Next(2) == 0 ? AuditoryTaskType.CountOddNumbers : AuditoryTaskType.CountEvenNumbers;
            int answer = 0;
            string spokenText = "";

            // Construct spoken text with pauses
            // Note: System.Speech processes punctuation as pauses
            spokenText = string.Join(", ", numbers);

            string instructionText = "";
            
            if (type == AuditoryTaskType.CountOddNumbers)
            {
                answer = numbers.Count(n => n % 2 != 0);
                instructionText = "How many ODD numbers did you hear?";
            }
            else
            {
                answer = numbers.Count(n => n % 2 == 0);
                instructionText = "How many EVEN numbers did you hear?";
            }

            return new AuditoryQuestion
            {
                Numbers = numbers,
                TaskType = type,
                CorrectAnswer = answer,
                AudioText = spokenText,
                InstructionText = instructionText,
                DifficultyLevel = DifficultyLevel.Level1, // Default for legacy
                SpeechRate = 0.0,
                HasBackgroundNoise = false
            };
        }
    }
}
