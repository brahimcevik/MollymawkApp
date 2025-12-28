using System.Collections.Generic;
using System.Linq;

namespace MollymawkApp.Core.Modules.Auditory
{
    /// <summary>
    /// Represents a single auditory memory question with all its properties.
    /// </summary>
    public class AuditoryQuestion
    {
        public List<int> Numbers { get; set; } = new();
        public AuditoryTaskType TaskType { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
        
        /// <summary>
        /// The correct answer. Can be an integer for most tasks, or a string for reverse sequence.
        /// </summary>
        public object CorrectAnswer { get; set; }
        
        /// <summary>
        /// The text to be spoken by TTS.
        /// </summary>
        public string AudioText { get; set; } = string.Empty;
        
        /// <summary>
        /// The instruction/question shown to the user AFTER audio plays.
        /// For MixedInstructions task type, this is shown after audio.
        /// </summary>
        public string InstructionText { get; set; } = string.Empty;
        
        /// <summary>
        /// Whether background noise should be played during audio.
        /// </summary>
        public bool HasBackgroundNoise { get; set; }
        
        /// <summary>
        /// Speech rate modifier (-10 to 10, where 0 is normal).
        /// </summary>
        public double SpeechRate { get; set; }
        
        /// <summary>
        /// For PositionQuery tasks, which position (1-indexed).
        /// </summary>
        public int? Position { get; set; }

        /// <summary>
        /// Validates user input against the correct answer.
        /// Supports both numeric and string answers (for reverse sequence).
        /// </summary>
        public ValidationResult Validate(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return new ValidationResult { IsCorrect = false, Score = 0 };
            }

            // Handle reverse sequence (string comparison)
            if (TaskType == AuditoryTaskType.ReverseSequence)
            {
                var userSequence = input.Trim().Replace(" ", "").Replace(",", "");
                var correctSequence = CorrectAnswer.ToString()?.Replace(" ", "").Replace(",", "") ?? "";
                
                if (userSequence == correctSequence)
                {
                    return new ValidationResult { IsCorrect = true, Score = 100 };
                }
                
                // Partial credit: check if numbers match but order is wrong
                var userNumbers = ExtractNumbers(input);
                var correctNumbers = ExtractNumbers(CorrectAnswer.ToString() ?? "");
                
                if (userNumbers.Count == correctNumbers.Count && 
                    userNumbers.All(n => correctNumbers.Contains(n)))
                {
                    return new ValidationResult { IsCorrect = false, Score = 50 }; // Partial credit
                }
                
                return new ValidationResult { IsCorrect = false, Score = 0 };
            }

            // Handle Yes/No comparison tasks
            if (TaskType == AuditoryTaskType.Compare)
            {
                var normalizedInput = input.Trim().ToUpper();
                var normalizedAnswer = CorrectAnswer.ToString()?.Trim().ToUpper() ?? "";
                
                if (normalizedInput == normalizedAnswer || 
                    (normalizedInput == "YES" && normalizedAnswer == "Y") ||
                    (normalizedInput == "NO" && normalizedAnswer == "N") ||
                    (normalizedInput == "Y" && normalizedAnswer == "YES") ||
                    (normalizedInput == "N" && normalizedAnswer == "NO"))
                {
                    return new ValidationResult { IsCorrect = true, Score = 100 };
                }
                
                return new ValidationResult { IsCorrect = false, Score = 0 };
            }

            // Handle numeric answers
            if (int.TryParse(input.Trim(), out int userValue))
            {
                if (CorrectAnswer is int correctInt)
                {
                    bool isCorrect = userValue == correctInt;
                    return new ValidationResult 
                    { 
                        IsCorrect = isCorrect, 
                        Score = isCorrect ? 100 : 0 
                    };
                }
                
                if (int.TryParse(CorrectAnswer.ToString(), out int correctParsed))
                {
                    bool isCorrect = userValue == correctParsed;
                    return new ValidationResult 
                    { 
                        IsCorrect = isCorrect, 
                        Score = isCorrect ? 100 : 0 
                    };
                }
            }

            return new ValidationResult { IsCorrect = false, Score = 0 };
        }

        private List<int> ExtractNumbers(string input)
        {
            var numbers = new List<int>();
            var parts = input.Split(new[] { ' ', ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var part in parts)
            {
                if (int.TryParse(part.Trim(), out int num))
                {
                    numbers.Add(num);
                }
            }
            
            return numbers;
        }
    }

    /// <summary>
    /// Result of validating a user's answer.
    /// </summary>
    public class ValidationResult
    {
        public bool IsCorrect { get; set; }
        public int Score { get; set; } // 0-100, can be partial credit
    }
}

