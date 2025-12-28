namespace MollymawkApp.Core.Interfaces
{
    public interface IScoringService
    {
        void AddResult(bool isCorrect, double responseTimeMs);
        void Reset();
        int CurrentScore { get; }
        int CorrectAnswers { get; }
        int WrongAnswers { get; }
    }

    public interface IQuestionGenerator<T>
    {
        T GenerateQuestion();
    }
}
