namespace MollymawkApp.Core.Modules.Auditory
{
    /// <summary>
    /// Represents the difficulty level of an auditory question.
    /// Determines number range, count, task complexity, and scoring multiplier.
    /// </summary>
    public enum DifficultyLevel
    {
        Level1 = 1, // Easy
        Level2 = 2, // Medium
        Level3 = 3, // Hard
        Level4 = 4  // Expert
    }

    /// <summary>
    /// Configuration for each difficulty level.
    /// </summary>
    public static class DifficultyLevelConfig
    {
        public static (int MinCount, int MaxCount) GetNumberCountRange(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => (4, 6),
                DifficultyLevel.Level2 => (6, 9),
                DifficultyLevel.Level3 => (8, 12),
                DifficultyLevel.Level4 => (10, 15),
                _ => (4, 6)
            };
        }

        public static (int MinValue, int MaxValue) GetNumberValueRange(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => (1, 9),
                DifficultyLevel.Level2 => (0, 20),
                DifficultyLevel.Level3 => (0, 99),
                DifficultyLevel.Level4 => (0, 99),
                _ => (1, 9)
            };
        }

        public static double GetSpeechRate(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => 0.0, // Normal
                DifficultyLevel.Level2 => 0.0, // Normal
                DifficultyLevel.Level3 => 0.0, // Normal
                DifficultyLevel.Level4 => 0.5, // Slightly faster
                _ => 0.0
            };
        }

        public static bool RequiresBackgroundNoise(DifficultyLevel level)
        {
            return level == DifficultyLevel.Level4;
        }

        public static double GetDifficultyMultiplier(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => 1.0,
                DifficultyLevel.Level2 => 1.5,
                DifficultyLevel.Level3 => 2.0,
                DifficultyLevel.Level4 => 2.5,
                _ => 1.0
            };
        }

        public static int GetTimeLimitSeconds(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => 10,
                DifficultyLevel.Level2 => 12,
                DifficultyLevel.Level3 => 15,
                DifficultyLevel.Level4 => 15,
                _ => 10
            };
        }

        public static AuditoryTaskType[] GetAvailableTaskTypes(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Level1 => new[]
                {
                    AuditoryTaskType.CountOddNumbers,
                    AuditoryTaskType.CountEvenNumbers,
                    AuditoryTaskType.FirstNumber,
                    AuditoryTaskType.LastNumber
                },
                DifficultyLevel.Level2 => new[]
                {
                    AuditoryTaskType.SumOfNumbers,
                    AuditoryTaskType.LargestNumber,
                    AuditoryTaskType.SmallestNumber,
                    AuditoryTaskType.PositionQuery,
                    AuditoryTaskType.CountOddNumbers, // Keep easy tasks available
                    AuditoryTaskType.CountEvenNumbers
                },
                DifficultyLevel.Level3 => new[]
                {
                    AuditoryTaskType.ReverseSequence,
                    AuditoryTaskType.Compare,
                    AuditoryTaskType.SumOfNumbers,
                    AuditoryTaskType.PositionQuery,
                    AuditoryTaskType.LargestNumber,
                    AuditoryTaskType.SmallestNumber
                },
                DifficultyLevel.Level4 => new[]
                {
                    AuditoryTaskType.MixedInstructions,
                    AuditoryTaskType.SumOfEvenNumbers,
                    AuditoryTaskType.SumOfOddNumbers,
                    AuditoryTaskType.ReverseSequence,
                    AuditoryTaskType.Compare
                },
                _ => new[] { AuditoryTaskType.CountOddNumbers }
            };
        }
    }
}

