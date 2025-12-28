using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Services;

namespace MollymawkApp.Core.Modules.Auditory
{
    /// <summary>
    /// Adaptive question generator that creates questions based on difficulty level
    /// and implements adaptive difficulty adjustment logic.
    /// </summary>
    public class AdaptiveAuditoryQuestionGenerator : IQuestionGenerator<AuditoryQuestion>
    {
        private readonly Random _random = new Random();
        private DifficultyLevel _currentDifficulty = DifficultyLevel.Level1;
        private int _consecutiveCorrect = 0;
        private int _consecutiveWrong = 0;

        /// <summary>
        /// Gets or sets the current difficulty level.
        /// </summary>
        public DifficultyLevel CurrentDifficulty
        {
            get => _currentDifficulty;
            set => _currentDifficulty = value;
        }

        /// <summary>
        /// Generates a question based on the current difficulty level.
        /// </summary>
        public AuditoryQuestion GenerateQuestion()
        {
            var (minCount, maxCount) = DifficultyLevelConfig.GetNumberCountRange(_currentDifficulty);
            var (minValue, maxValue) = DifficultyLevelConfig.GetNumberValueRange(_currentDifficulty);
            
            int count = _random.Next(minCount, maxCount + 1);
            var numbers = new List<int>();
            
            for (int i = 0; i < count; i++)
            {
                numbers.Add(_random.Next(minValue, maxValue + 1));
            }

            // Select task type based on difficulty
            var availableTasks = DifficultyLevelConfig.GetAvailableTaskTypes(_currentDifficulty);
            var taskType = availableTasks[_random.Next(availableTasks.Length)];

            // Generate question based on task type
            var question = CreateQuestion(numbers, taskType, _currentDifficulty);
            
            return question;
        }

        /// <summary>
        /// Records a correct answer and adjusts difficulty if needed.
        /// </summary>
        public void RecordCorrect()
        {
            _consecutiveCorrect++;
            _consecutiveWrong = 0;

            // Increase difficulty after 2 consecutive correct answers
            if (_consecutiveCorrect >= 2 && _currentDifficulty < DifficultyLevel.Level4)
            {
                _currentDifficulty = (DifficultyLevel)((int)_currentDifficulty + 1);
                _consecutiveCorrect = 0;
            }
        }

        /// <summary>
        /// Records a wrong answer and adjusts difficulty if needed.
        /// </summary>
        public void RecordWrong()
        {
            _consecutiveWrong++;
            _consecutiveCorrect = 0;

            // Decrease difficulty after 2 consecutive wrong answers
            if (_consecutiveWrong >= 2 && _currentDifficulty > DifficultyLevel.Level1)
            {
                _currentDifficulty = (DifficultyLevel)((int)_currentDifficulty - 1);
                _consecutiveWrong = 0;
            }
        }

        /// <summary>
        /// Resets the adaptive state.
        /// </summary>
        public void Reset()
        {
            _currentDifficulty = DifficultyLevel.Level1;
            _consecutiveCorrect = 0;
            _consecutiveWrong = 0;
        }

        private AuditoryQuestion CreateQuestion(List<int> numbers, AuditoryTaskType taskType, DifficultyLevel level)
        {
            var question = new AuditoryQuestion
            {
                Numbers = numbers,
                TaskType = taskType,
                DifficultyLevel = level,
                SpeechRate = DifficultyLevelConfig.GetSpeechRate(level),
                HasBackgroundNoise = DifficultyLevelConfig.RequiresBackgroundNoise(level)
            };

            // Generate audio text
            question.AudioText = GenerateAudioText(numbers, taskType);

            // Calculate correct answer and instruction
            switch (taskType)
            {
                case AuditoryTaskType.CountOddNumbers:
                    question.CorrectAnswer = numbers.Count(n => n % 2 != 0);
                    question.InstructionText = "How many ODD numbers did you hear?";
                    break;

                case AuditoryTaskType.CountEvenNumbers:
                    question.CorrectAnswer = numbers.Count(n => n % 2 == 0);
                    question.InstructionText = "How many EVEN numbers did you hear?";
                    break;

                case AuditoryTaskType.FirstNumber:
                    question.CorrectAnswer = numbers[0];
                    question.InstructionText = "What was the FIRST number you heard?";
                    break;

                case AuditoryTaskType.LastNumber:
                    question.CorrectAnswer = numbers[numbers.Count - 1];
                    question.InstructionText = "What was the LAST number you heard?";
                    break;

                case AuditoryTaskType.SumOfNumbers:
                    question.CorrectAnswer = numbers.Sum();
                    question.InstructionText = "What is the SUM of all numbers you heard?";
                    break;

                case AuditoryTaskType.LargestNumber:
                    question.CorrectAnswer = numbers.Max();
                    question.InstructionText = "What was the LARGEST number you heard?";
                    break;

                case AuditoryTaskType.SmallestNumber:
                    question.CorrectAnswer = numbers.Min();
                    question.InstructionText = "What was the SMALLEST number you heard?";
                    break;

                case AuditoryTaskType.PositionQuery:
                    int position = _random.Next(1, numbers.Count + 1);
                    question.Position = position;
                    question.CorrectAnswer = numbers[position - 1];
                    question.InstructionText = $"What was the {GetOrdinal(position)} number you heard?";
                    break;

                case AuditoryTaskType.ReverseSequence:
                    var reversed = numbers.ToList();
                    reversed.Reverse();
                    question.CorrectAnswer = string.Join(", ", reversed);
                    question.InstructionText = "Type the numbers in REVERSE order (comma-separated):";
                    break;

                case AuditoryTaskType.Compare:
                    bool isLarger = numbers[numbers.Count - 1] > numbers[0];
                    question.CorrectAnswer = isLarger ? "Yes" : "No";
                    question.InstructionText = "Was the LAST number LARGER than the FIRST number? (Yes/No)";
                    break;

                case AuditoryTaskType.MixedInstructions:
                    // For mixed instructions, show instruction AFTER audio
                    question.CorrectAnswer = numbers.Sum();
                    question.InstructionText = "Now: What is the SUM of all numbers you heard?";
                    break;

                case AuditoryTaskType.SumOfEvenNumbers:
                    question.CorrectAnswer = numbers.Where(n => n % 2 == 0).Sum();
                    question.InstructionText = "What is the SUM of all EVEN numbers you heard?";
                    break;

                case AuditoryTaskType.SumOfOddNumbers:
                    question.CorrectAnswer = numbers.Where(n => n % 2 != 0).Sum();
                    question.InstructionText = "What is the SUM of all ODD numbers you heard?";
                    break;

                default:
                    question.CorrectAnswer = 0;
                    question.InstructionText = "Count the numbers.";
                    break;
            }

            return question;
        }

        private string GenerateAudioText(List<int> numbers, AuditoryTaskType taskType)
        {
            var sb = new StringBuilder();
            
            // For MixedInstructions, don't include instruction in audio
            if (taskType == AuditoryTaskType.MixedInstructions)
            {
                sb.Append("Listen carefully. ");
            }
            else
            {
                sb.Append("Listen to these numbers. ");
            }

            // Speak numbers with pauses
            for (int i = 0; i < numbers.Count; i++)
            {
                sb.Append(numbers[i]);
                if (i < numbers.Count - 1)
                {
                    sb.Append(", ");
                }
            }

            return sb.ToString();
        }

        private string GetOrdinal(int number)
        {
            return number switch
            {
                1 => "first",
                2 => "second",
                3 => "third",
                4 => "fourth",
                5 => "fifth",
                6 => "sixth",
                7 => "seventh",
                8 => "eighth",
                9 => "ninth",
                10 => "tenth",
                11 => "eleventh",
                12 => "twelfth",
                13 => "thirteenth",
                14 => "fourteenth",
                15 => "fifteenth",
                _ => $"{number}th"
            };
        }
    }
}

