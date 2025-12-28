using System;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Modules.Auditory;

namespace MollymawkApp.ViewModels.Modules
{
    public partial class AuditoryViewModel : BaseViewModel
    {
        private readonly IQuestionGenerator<AuditoryQuestion> _generator;
        private readonly ITimerService _timer;
        private readonly IScoringService _scoring;
        private readonly IResultRepository _repository;
        private readonly IAudioService _audioService;
        private readonly ITestFlowService _flowService;
        
        private int _questionCount = 0;
        private const int MaxQuestions = 5;

        [ObservableProperty]
        private AuditoryQuestion _currentQuestion;

        [ObservableProperty]
        private string _userInput;

        [ObservableProperty]
        private string _timerText;

        [ObservableProperty]
        private string _scoreText;

        [ObservableProperty]
        private string _feedbackMessage;
        
        [ObservableProperty]
        private string _promptText; // "Count Odd Numbers" or "Listening..."

        [ObservableProperty]
        private bool _isGameRunning;
        
        [ObservableProperty]
        private bool _isListening; // True when audio is playing

        public ICommand SubmitCommand { get; }
        public ICommand StartCommand { get; }

        public AuditoryViewModel(
            IQuestionGenerator<AuditoryQuestion> generator, 
            ITimerService timer, 
            IScoringService scoring,
            IResultRepository repository,
            IAudioService audioService,
            ITestFlowService flowService)
        {
            _generator = generator;
            _timer = timer;
            _scoring = scoring;
            _repository = repository;
            _audioService = audioService;
            _flowService = flowService;
            
            Title = "Auditory Memory";
            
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

        private async void NextQuestion()
        {
            if (_questionCount >= MaxQuestions)
            {
                FinishGame();
                return;
            }

            _questionCount++;
            UserInput = "";
            CurrentQuestion = _generator.GenerateQuestion();
            
            // Audio Phase
            IsListening = true;
            PromptText = "Listening...";
            
            // Speak the numbers
            await _audioService.SpeakAsync(CurrentQuestion.AudioText);
            
            // Estimate duration or wait (Simulated for this MVP as System.Speech makes it tricky to await without events)
            // A roughly accurate delay: 1 second per number + overhead
            int estimatedDelay = CurrentQuestion.Numbers.Count * 800 + 1000; 
            await Task.Delay(estimatedDelay);
            
            // Action Phase
            IsListening = false;
            PromptText = CurrentQuestion.TaskType == AuditoryTaskType.CountOddNumbers ? "How many ODD numbers?" : "How many EVEN numbers?";
            
            _timer.Start(TimeSpan.FromSeconds(10)); 
        }

        private async void FinishGame()
        {
            IsGameRunning = false;
            FeedbackMessage = "TEST COMPLETED!";
            _timer.Stop();
            _audioService.Stop();
            
            var result = new Core.Entities.ModuleResult
            {
                ModuleName = "AuditoryMemory",
                CompletedAt = DateTime.Now,
                Score = _scoring.CurrentScore,
                CorrectAnswers = _scoring.CorrectAnswers,
                WrongAnswers = _scoring.WrongAnswers
            };

            await _repository.AddResultAsync(result);

            // Notify flow service if in assessment mode
            if (_flowService.CurrentModule == Core.Interfaces.AssessmentModule.AuditoryMemory)
            {
                await System.Threading.Tasks.Task.Delay(2000);
                _flowService.CompleteCurrentModule();
            }
        }

        private async void SubmitAnswer()
        {
            if (!IsGameRunning || IsListening) return;

            _timer.Stop();
            var validationResult = CurrentQuestion.Validate(UserInput);
            bool correct = validationResult.IsCorrect;
            
            _scoring.AddResult(correct, _timer.Duration.TotalMilliseconds - _timer.CurrentTime.TotalMilliseconds);
            UpdateScoreDisplay();

            FeedbackMessage = correct ? "CORRECT" : $"WRONG! Answer: {CurrentQuestion.CorrectAnswer}";
            
            // Small delay to see feedback before next audio
            await Task.Delay(1500);
            NextQuestion();
        }

        private void OnTimeExpired(object sender, EventArgs e)
        {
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
