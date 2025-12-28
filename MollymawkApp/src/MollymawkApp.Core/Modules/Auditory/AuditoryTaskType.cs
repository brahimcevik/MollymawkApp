namespace MollymawkApp.Core.Modules.Auditory
{
    /// <summary>
    /// Defines the types of auditory tasks available in the assessment.
    /// Tasks are categorized by difficulty and cognitive load.
    /// </summary>
    public enum AuditoryTaskType
    {
        // Easy tasks (Level 1)
        CountOddNumbers,
        CountEvenNumbers,
        FirstNumber,
        LastNumber,

        // Medium tasks (Level 2)
        SumOfNumbers,
        LargestNumber,
        SmallestNumber,
        PositionQuery, // "What was the 3rd number?"

        // Hard tasks (Level 3)
        ReverseSequence, // Type numbers in reverse order
        Compare, // "Was the last number larger than the first? (Yes/No)"

        // Expert tasks (Level 4)
        MixedInstructions, // Instruction given AFTER audio
        SumOfEvenNumbers, // Dual task: filter and sum
        SumOfOddNumbers, // Dual task: filter and sum
    }
}

