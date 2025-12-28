using MollymawkApp.Core.Modules.Auditory;

namespace MollymawkApp.Core.Interfaces
{
    /// <summary>
    /// Enhanced scoring service interface that supports difficulty multipliers and speed bonuses.
    /// </summary>
    public interface IEnhancedScoringService : IScoringService
    {
        /// <summary>
        /// Adds a result with enhanced scoring based on difficulty and speed.
        /// </summary>
        void AddResult(bool isCorrect, double responseTimeMs, DifficultyLevel difficultyLevel, int partialScore = 100);

        /// <summary>
        /// Gets the maximum difficulty level reached during the session.
        /// </summary>
        DifficultyLevel MaxDifficultyReached { get; }

        /// <summary>
        /// Gets the average response time in milliseconds.
        /// </summary>
        double AverageResponseTimeMs { get; }
    }
}

