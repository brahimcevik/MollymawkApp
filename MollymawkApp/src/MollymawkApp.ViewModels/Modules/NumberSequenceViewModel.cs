using System;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Modules.Sequence;

namespace MollymawkApp.ViewModels.Modules
{
    public partial class NumberSequenceViewModel : BaseViewModel
    {
        private readonly IQuestionGenerator<NumberSequenceQuestion> _generator;
        private readonly ITimerService _timer;
        private readonly IScoringService _scoring;
        private readonly IResultRepository _repository;
        private readonly ITestFlowService _flowService;
        private int _questionCount = 0;
        private const int MaxQuestions = 5;

        [ObservableProperty]
        private NumberSequenceQuestion _currentQuestion;

        [ObservableProperty]
        private string _userInput;

        [ObservableProperty]
        private string _timerText;

        [ObservableProperty]
        private string _scoreText;

        [ObservableProperty]
        private string _feedbackMessage;
        
        [ObservableProperty]
        private string _promptText;

        [ObservableProperty]
        private bool _isGameRunning;

        public ICommand SubmitCommand { get; }
        public ICommand StartCommand { get; }

        public NumberSequenceViewModel(
            IQuestionGenerator<NumberSequenceQuestion> generator, 
            ITimerService timer, 
            IScoringService scoring,
            IResultRepository repository,
            ITestFlowService flowService)
        {
            _generator = generator;
            _timer = timer;
            _scoring = scoring;
            _repository = repository;
            _flowService = flowService;
            
            Title = "Number Sequence Analysis";
            
            _timer.Tick += OnTimerTick;
            _timer.TimeExpired += OnTimeExpired;

            SubmitCommand = new RelayCommand(SubmitAnswer);
            StartCommand = new RelayCommand(StartGame);
            
            UpdateScoreDisplay();
        }

        private void StartGame()
        {
            _scoring.Reset();
            _questionCount = 0;
            UpdateScoreDisplay();
            IsGameRunning = true;
            FeedbackMessage = "";
            NextQuestion();
        }

        private void NextQuestion()
        {
            if (_questionCount >= MaxQuestions)
            {
                FinishGame();
                return;
            }

            _questionCount++;
            UserInput = "";
            CurrentQuestion = _generator.GenerateQuestion();
            PromptText = CurrentQuestion.GetPrompt();
            
            _timer.Start(TimeSpan.FromSeconds(15)); // More time for parsing
        }

        private async void FinishGame()
        {
            IsGameRunning = false;
            FeedbackMessage = "TEST COMPLETED!";
            _timer.Stop();
            
            var result = new Core.Entities.ModuleResult
            {
                ModuleName = "NumberSequence",
                CompletedAt = DateTime.Now,
                Score = _scoring.CurrentScore,
                CorrectAnswers = _scoring.CorrectAnswers,
                WrongAnswers = _scoring.WrongAnswers
            };

            await _repository.AddResultAsync(result);

            // Notify flow service if in assessment mode
            if (_flowService.CurrentModule == Core.Interfaces.AssessmentModule.NumberSequence)
            {
                await System.Threading.Tasks.Task.Delay(2000);
                _flowService.CompleteCurrentModule();
            }
        }

        private void SubmitAnswer()
        {
            if (!IsGameRunning || CurrentQuestion == null) return;

            _timer.Stop();
            bool correct = CurrentQuestion.Validate(UserInput);
            
            _scoring.AddResult(correct, _timer.Duration.TotalMilliseconds - _timer.CurrentTime.TotalMilliseconds);
            UpdateScoreDisplay();

            FeedbackMessage = correct ? "CORRECT" : $"WRONG! Answer: {CurrentQuestion.CorrectAnswer}";
            
            NextQuestion();
        }

        private void OnTimeExpired(object sender, EventArgs e)
        {
            // Auto submit as wrong
            UserInput = "TIMEOUT";
            SubmitAnswer();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            TimerText = _timer.CurrentTime.ToString(@"ss\.f");
        }

        private void UpdateScoreDisplay()
        {
            ScoreText = $"Score: {_scoring.CurrentScore} | Correct: {_scoring.CorrectAnswers}";
        }
    }
}
