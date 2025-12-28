using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Modules.Arithmetic;

namespace MollymawkApp.ViewModels.Modules
{
    public partial class ArithmeticViewModel : BaseViewModel
    {
        private readonly IQuestionGenerator<ArithmeticQuestion> _generator;
        private readonly ITimerService _timer;
        private readonly IScoringService _scoring;
        private readonly IResultRepository _repository;
        private readonly ITestFlowService _flowService;
        private readonly ISettingsService _settingsService;
        private int _questionCount = 0;
        private int MaxQuestions => _settingsService.Settings.ArithmeticQuestionCount;

        [ObservableProperty]
        private ArithmeticQuestion _currentQuestion;

        [ObservableProperty]
        private string _userInput;

        [ObservableProperty]
        private string _timerText;

        [ObservableProperty]
        private string _scoreText;

        [ObservableProperty]
        private string _feedbackMessage;

        [ObservableProperty]
        private bool _isGameRunning;

        public ICommand SubmitCommand { get; }
        public ICommand StartCommand { get; }

        public ArithmeticViewModel(
            IQuestionGenerator<ArithmeticQuestion> generator, 
            ITimerService timer, 
            IScoringService scoring,
            IResultRepository repository,
            ITestFlowService flowService,
            ISettingsService settingsService)
        {
            _generator = generator;
            _timer = timer;
            _scoring = scoring;
            _repository = repository;
            _flowService = flowService;
            _settingsService = settingsService;
            
            Title = "Arithmetic Module";
            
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
            _timer.Start(TimeSpan.FromSeconds(_settingsService.Settings.ArithmeticTimeLimit)); 
        }

        private async void FinishGame()
        {
            IsGameRunning = false;
            FeedbackMessage = "TEST COMPLETED!";
            _timer.Stop();
            
            var result = new Core.Entities.ModuleResult
            {
                ModuleName = "Arithmetic",
                CompletedAt = DateTime.Now,
                Score = _scoring.CurrentScore,
                CorrectAnswers = _scoring.CorrectAnswers,
                WrongAnswers = _scoring.WrongAnswers
            };

            await _repository.AddResultAsync(result);
            
            // Notify flow service if in assessment mode
            if (_flowService.CurrentModule == Core.Interfaces.AssessmentModule.Arithmetic)
            {
                await System.Threading.Tasks.Task.Delay(2000); // Show results briefly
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
            
            // Brief pause could be managed here, but for now we go instant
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
