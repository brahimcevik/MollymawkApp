using System.Collections.Generic;

namespace MollymawkApp.Core.Modules.Sequence
{
    public enum SequenceTaskType
    {
        FindSmallest,
        FindLargest,
        FindSecondSmallest,
        FindSecondLargest
    }

    public class NumberSequenceQuestion
    {
        public required IReadOnlyList<int> Numbers { get; set; }
        public SequenceTaskType TaskType { get; set; }
        public int CorrectAnswer { get; set; }
        
        public string GetPrompt()
        {
            return TaskType switch
            {
                SequenceTaskType.FindSmallest => "Find the Smallest Number",
                SequenceTaskType.FindLargest => "Find the Largest Number",
                SequenceTaskType.FindSecondSmallest => "Find the 2nd Smallest Number",
                SequenceTaskType.FindSecondLargest => "Find the 2nd Largest Number",
                _ => "Unknown Task"
            };
        }

        public bool Validate(string input)
        {
             if (int.TryParse(input, out int val))
             {
                 return val == CorrectAnswer;
             }
             return false;
        }
    }
}
