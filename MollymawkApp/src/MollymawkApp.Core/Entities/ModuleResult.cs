using System;

namespace MollymawkApp.Core.Entities
{
    public class ModuleResult
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } // "Arithmetic", "Sequence", etc.
        public DateTime CompletedAt { get; set; }
        public int Score { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public double AverageResponseTimeMs { get; set; }
        
        // Enhanced fields for Auditory module
        public int? MaxDifficultyReached { get; set; } // 1-4 for DifficultyLevel
        public string? TaskTypesAttempted { get; set; } // Comma-separated list
        public double? AverageReactionTimeMs { get; set; }
        public string? AdditionalMetadata { get; set; } // JSON for future extensibility
    }
}
