using System;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Modules.Auditory;

namespace MollymawkApp.Core.Services
{
    /// <summary>
    /// Enhanced scoring engine that supports difficulty multipliers and speed bonuses.
    /// </summary>
    public class EnhancedScoringEngine : IEnhancedScoringService
    {
        private const int BasePointsCorrect = 100;
        private const int BasePointsWrong = -50;
        private const int FastThresholdMs = 3000; // < 3 seconds = fast
        private const int MediumThresholdMs = 6000; // 3-6 seconds = medium
        private const int FastBonus = 50;
        private const int MediumBonus = 25;

        public int CurrentScore { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int WrongAnswers { get; private set; }
        public double AverageResponseTimeMs { get; private set; }
        public DifficultyLevel MaxDifficultyReached { get; private set; } = DifficultyLevel.Level1;

        private double _totalResponseTimeMs = 0;
        private int _totalQuestions = 0;

        /// <summary>
        /// Adds a result with enhanced scoring based on difficulty and speed.
        /// </summary>
        public void AddResult(bool isCorrect, double responseTimeMs, DifficultyLevel difficultyLevel, int partialScore = 100)
        {
            _totalQuestions++;
            _totalResponseTimeMs += responseTimeMs;
            AverageResponseTimeMs = _totalResponseTimeMs / _totalQuestions;

            // Update max difficulty reached
            if (difficultyLevel > MaxDifficultyReached)
            {
                MaxDifficultyReached = difficultyLevel;
            }

            // Calculate base score
            int baseScore = isCorrect ? BasePointsCorrect : BasePointsWrong;
            
            // Apply partial credit if applicable
            if (isCorrect && partialScore < 100)
            {
                baseScore = (int)(BasePointsCorrect * (partialScore / 100.0));
            }

            // Calculate speed bonus (only for correct answers)
            int speedBonus = 0;
            if (isCorrect)
            {
                if (responseTimeMs < FastThresholdMs)
                {
                    speedBonus = FastBonus;
                }
                else if (responseTimeMs < MediumThresholdMs)
                {
                    speedBonus = MediumBonus;
                }
            }

            // Get difficulty multiplier
            double multiplier = DifficultyLevelConfig.GetDifficultyMultiplier(difficultyLevel);

            // Calculate final score
            int finalScore = (int)Math.Round((baseScore + speedBonus) * multiplier);

            // Apply to total score
            CurrentScore += finalScore;
            if (CurrentScore < 0)
            {
                CurrentScore = 0;
            }

            if (isCorrect)
            {
                CorrectAnswers++;
            }
            else
            {
                WrongAnswers++;
            }
        }

        /// <summary>
        /// Legacy method for backward compatibility.
        /// </summary>
        public void AddResult(bool isCorrect, double responseTimeMs)
        {
            AddResult(isCorrect, responseTimeMs, DifficultyLevel.Level1);
        }

        public void Reset()
        {
            CurrentScore = 0;
            CorrectAnswers = 0;
            WrongAnswers = 0;
            AverageResponseTimeMs = 0;
            MaxDifficultyReached = DifficultyLevel.Level1;
            _totalResponseTimeMs = 0;
            _totalQuestions = 0;
        }
    }
}

