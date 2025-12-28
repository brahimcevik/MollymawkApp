using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Services
{
    public class ScoringEngine : IScoringService
    {
        public int CurrentScore { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int WrongAnswers { get; private set; }
        
        private const int PointsPerCorrect = 100;
        private const int PenaltyPerWrong = 50;

        public void AddResult(bool isCorrect, double responseTimeMs)
        {
            if (isCorrect)
            {
                CorrectAnswers++;
                // Bonus for speed could be added here
                CurrentScore += PointsPerCorrect;
            }
            else
            {
                WrongAnswers++;
                CurrentScore -= PenaltyPerWrong;
                if (CurrentScore < 0) CurrentScore = 0;
            }
        }

        public void Reset()
        {
            CurrentScore = 0;
            CorrectAnswers = 0;
            WrongAnswers = 0;
        }
    }
}
