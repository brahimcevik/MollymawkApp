using System;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Modules.Auditory;
using MollymawkApp.Core.Services;

namespace MollymawkApp.ViewModels.Modules
{
    /// <summary>
    /// Enhanced Auditory ViewModel with multi-stage flow and adaptive difficulty.
    /// </summary>
    public partial class EnhancedAuditoryViewModel : BaseViewModel
    {
        private readonly AdaptiveAuditoryQuestionGenerator _generator;
        private readonly ITimerService _timer;
        private readonly IEnhancedScoringService _scoring;
        private readonly IResultRepository _repository;
        private readonly IAudioService _audioService;
        private readonly ITestFlowService _flowService;
        
        private int _questionCount = 0;
        private const int MaxQuestions = 10; // Increased for professional assessment
        private DateTime _audioStartTime;
        private DateTime _answerStartTime;
        private double _reactionTimeMs = 0;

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
        private string _promptText;

        [ObservableProperty]
        private bool _isGameRunning;
        
        [ObservableProperty]
        private bool _isListening;

        [ObservableProperty]
        private bool _isThinkingGap;

        [ObservableProperty]
        private bool _isAnswerPhase;

        [ObservableProperty]
        private string _currentStageText;

        [ObservableProperty]
        private int _currentQuestionNumber;

        [ObservableProperty]
        private string _difficultyText;

        [ObservableProperty]
        private double _waveformAnimationProgress;

        public ICommand SubmitCommand { get; }
        public ICommand StartCommand { get; }

        public EnhancedAuditoryViewModel(
            AdaptiveAuditoryQuestionGenerator generator, 
            ITimerService timer, 
            IEnhancedScoringService scoring,
            IResultRepository repository,
            IAudioService audioService,
            ITestFlowService flowService)
        {
            try
            {
                SimpleLogger.Log("EnhancedAuditoryViewModel: Constructor started");
                
                _generator = generator;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Generator assigned");
                
                _timer = timer;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Timer assigned");
                
                _scoring = scoring;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Scoring assigned");
                
                _repository = repository;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Repository assigned");
                
                _audioService = audioService;
                SimpleLogger.Log("EnhancedAuditoryViewModel: AudioService assigned");
                
                _flowService = flowService;
                SimpleLogger.Log("EnhancedAuditoryViewModel: FlowService assigned");
                
                Title = "Professional Auditory Memory Assessment";
                SimpleLogger.Log("EnhancedAuditoryViewModel: Title set");
                
                _timer.Tick += OnTimerTick;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Timer.Tick event subscribed");
                
                _timer.TimeExpired += OnTimeExpired;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Timer.TimeExpired event subscribed");
                
                _audioService.AudioCompleted += OnAudioCompleted;
                SimpleLogger.Log("EnhancedAuditoryViewModel: AudioService.AudioCompleted event subscribed");
                
                _audioService.AudioStarted += OnAudioStarted;
                SimpleLogger.Log("EnhancedAuditoryViewModel: AudioService.AudioStarted event subscribed");

                SubmitCommand = new RelayCommand(SubmitAnswer);
                SimpleLogger.Log("EnhancedAuditoryViewModel: SubmitCommand created");
                
                StartCommand = new RelayCommand(StartGame);
                SimpleLogger.Log("EnhancedAuditoryViewModel: StartCommand created");
                
                // Initialize properties
                UserInput = "";
                TimerText = "00.0";
                ScoreText = "Score: 0 | Correct: 0 | Wrong: 0";
                FeedbackMessage = "";
                PromptText = "";
                CurrentStageText = "";
                DifficultyText = "";
                CurrentQuestionNumber = 0;
                IsGameRunning = false;
                IsListening = false;
                IsThinkingGap = false;
                IsAnswerPhase = false;
                WaveformAnimationProgress = 0;
                SimpleLogger.Log("EnhancedAuditoryViewModel: Properties initialized");
                
                UpdateScoreDisplay();
                SimpleLogger.Log("EnhancedAuditoryViewModel: Constructor completed successfully");
            }
            catch (Exception ex)
            {
                SimpleLogger.LogError("EnhancedAuditoryViewModel: Constructor failed", ex);
                throw;
            }
        }

        private void StartGame()
        {
            _scoring.Reset();
            _generator.Reset();
            _questionCount = 0;
            UpdateScoreDisplay();
            IsGameRunning = true;
            FeedbackMessage = "";
            CurrentQuestionNumber = 0;
            NextQuestion();
        }

        private async void NextQuestion()
        {
            if (_questionCount >= MaxQuestions)
            {
                await FinishGame();
                return;
            }

            _questionCount++;
            CurrentQuestionNumber = _questionCount;
            UserInput = "";
            CurrentQuestion = _generator.GenerateQuestion();
            
            UpdateDifficultyDisplay();
            
            // Stage A: Instruction Preview
            await ShowInstructionPreview();
            
            // Stage B: Listening Phase
            await StartListeningPhase();
        }

        private async Task ShowInstructionPreview()
        {
            CurrentStageText = "Get Ready";
            PromptText = "Listen carefully. You will be asked a question after.";
            IsListening = false;
            IsThinkingGap = false;
            IsAnswerPhase = false;
            
            await Task.Delay(2000); // 2 second preview
        }

        private async Task StartListeningPhase()
        {
            CurrentStageText = "Listening";
            IsListening = true;
            IsThinkingGap = false;
            IsAnswerPhase = false;
            PromptText = "Listening...";
            
            // Configure audio service
            _audioService.SetRate(CurrentQuestion.SpeechRate);
            _audioService.EnableBackgroundNoise(CurrentQuestion.HasBackgroundNoise);
            
            // Start waveform animation
            StartWaveformAnimation();
            
            _audioStartTime = DateTime.Now;
            
            // Speak the audio text
            await _audioService.SpeakAsync(CurrentQuestion.AudioText);
            
            // Audio completion is handled by OnAudioCompleted event
        }

        private void OnAudioStarted(object sender, EventArgs e)
        {
            // Audio started
        }

        private async void OnAudioCompleted(object sender, EventArgs e)
        {
            IsListening = false;
            StopWaveformAnimation();
            
            // Stage C: Thinking Gap
            await ShowThinkingGap();
            
            // Stage D: Task Prompt
            await ShowTaskPrompt();
            
            // Stage E: Answer Phase
            StartAnswerPhase();
        }

        private async Task ShowThinkingGap()
        {
            CurrentStageText = "Processing";
            IsThinkingGap = true;
            PromptText = "Think...";
            
            await Task.Delay(1500); // 1.5 second thinking gap
        }

        private async Task ShowTaskPrompt()
        {
            CurrentStageText = "Question";
            IsThinkingGap = false;
            
            // For MixedInstructions, show instruction now
            if (CurrentQuestion.TaskType == AuditoryTaskType.MixedInstructions)
            {
                PromptText = CurrentQuestion.InstructionText;
            }
            else
            {
                PromptText = CurrentQuestion.InstructionText;
            }
            
            await Task.Delay(500); // Brief pause before answer phase
        }

        private void StartAnswerPhase()
        {
            CurrentStageText = "Answer";
            IsAnswerPhase = true;
            
            _answerStartTime = DateTime.Now;
            _reactionTimeMs = (_answerStartTime - _audioStartTime).TotalMilliseconds;
            
            int timeLimit = DifficultyLevelConfig.GetTimeLimitSeconds(CurrentQuestion.DifficultyLevel);
            _timer.Start(TimeSpan.FromSeconds(timeLimit));
        }

        private async void SubmitAnswer()
        {
            if (!IsAnswerPhase || string.IsNullOrWhiteSpace(UserInput)) return;

            _timer.Stop();
            
            var answerTime = (DateTime.Now - _answerStartTime).TotalMilliseconds;
            var totalTime = (DateTime.Now - _audioStartTime).TotalMilliseconds;
            
            var validationResult = CurrentQuestion.Validate(UserInput);
            
            // Record result in generator for adaptive difficulty
            if (validationResult.IsCorrect)
            {
                _generator.RecordCorrect();
            }
            else
            {
                _generator.RecordWrong();
            }
            
            // Add result with enhanced scoring
            _scoring.AddResult(
                validationResult.IsCorrect, 
                totalTime, 
                CurrentQuestion.DifficultyLevel,
                validationResult.Score);
            
            UpdateScoreDisplay();

            // Stage F: Feedback
            await ShowFeedback(validationResult);
            
            // Small delay before next question
            await Task.Delay(2000);
            NextQuestion();
        }

        private async Task ShowFeedback(ValidationResult validationResult)
        {
            IsAnswerPhase = false;
            CurrentStageText = "Feedback";
            
            if (validationResult.IsCorrect)
            {
                FeedbackMessage = $"✓ CORRECT! (+{GetPointsEarned(validationResult, totalTime: (DateTime.Now - _audioStartTime).TotalMilliseconds)})";
            }
            else
            {
                var correctAnswerText = CurrentQuestion.CorrectAnswer?.ToString() ?? "N/A";
                FeedbackMessage = $"✗ INCORRECT. Correct answer: {correctAnswerText}";
            }
        }

        private int GetPointsEarned(ValidationResult validationResult, double totalTime)
        {
            // This is a simplified calculation for display
            int baseScore = validationResult.IsCorrect ? 100 : -50;
            int speedBonus = 0;
            
            if (validationResult.IsCorrect && totalTime < 3000)
            {
                speedBonus = 50;
            }
            else if (validationResult.IsCorrect && totalTime < 6000)
            {
                speedBonus = 25;
            }
            
            double multiplier = DifficultyLevelConfig.GetDifficultyMultiplier(CurrentQuestion.DifficultyLevel);
            return (int)Math.Round((baseScore + speedBonus) * multiplier);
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
            ScoreText = $"Score: {_scoring.CurrentScore} | Correct: {_scoring.CorrectAnswers} | Wrong: {_scoring.WrongAnswers}";
        }

        private void UpdateDifficultyDisplay()
        {
            if (CurrentQuestion != null)
            {
                DifficultyText = $"Difficulty: Level {(int)CurrentQuestion.DifficultyLevel} ({CurrentQuestion.DifficultyLevel})";
            }
            else
            {
                DifficultyText = "Difficulty: Not Started";
            }
        }

        private async void StartWaveformAnimation()
        {
            // Simple waveform animation simulation
            while (IsListening)
            {
                for (double i = 0; i <= 1.0 && IsListening; i += 0.1)
                {
                    WaveformAnimationProgress = i;
                    await Task.Delay(100);
                }
                for (double i = 1.0; i >= 0 && IsListening; i -= 0.1)
                {
                    WaveformAnimationProgress = i;
                    await Task.Delay(100);
                }
            }
        }

        private void StopWaveformAnimation()
        {
            WaveformAnimationProgress = 0;
        }

        private async Task FinishGame()
        {
            IsGameRunning = false;
            IsAnswerPhase = false;
            IsListening = false;
            FeedbackMessage = "ASSESSMENT COMPLETED!";
            _timer.Stop();
            _audioService.Stop();
            
            var result = new Core.Entities.ModuleResult
            {
                ModuleName = "AuditoryMemory",
                CompletedAt = DateTime.Now,
                Score = _scoring.CurrentScore,
                CorrectAnswers = _scoring.CorrectAnswers,
                WrongAnswers = _scoring.WrongAnswers,
                AverageResponseTimeMs = _scoring.AverageResponseTimeMs,
                MaxDifficultyReached = (int)_scoring.MaxDifficultyReached,
                AverageReactionTimeMs = _scoring.AverageResponseTimeMs
            };

            await _repository.AddResultAsync(result);

            // Notify flow service if in assessment mode
            if (_flowService.CurrentModule == Core.Interfaces.AssessmentModule.AuditoryMemory)
            {
                await Task.Delay(3000);
                _flowService.CompleteCurrentModule();
            }
        }
    }
}

