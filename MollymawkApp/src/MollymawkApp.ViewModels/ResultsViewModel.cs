using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Entities;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.ViewModels
{
    public partial class ResultsViewModel : BaseViewModel
    {
        private readonly IResultRepository _repository;
        private readonly ITestFlowService _flowService;
        private readonly IScoringService _scoring;

        [ObservableProperty]
        private int _totalScore;

        [ObservableProperty]
        private int _totalCorrect;

        [ObservableProperty]
        private int _totalWrong;

        [ObservableProperty]
        private ObservableCollection<ModuleResult> _moduleResults;

        public ICommand BackCommand { get; }

        public ResultsViewModel(
            IResultRepository repository, 
            ITestFlowService flowService,
            IScoringService scoring)
        {
            _repository = repository;
            _flowService = flowService;
            _scoring = scoring;

            Title = "Assessment Results";
            _moduleResults = new ObservableCollection<ModuleResult>();

            BackCommand = new RelayCommand(GoBack);
        }

        public async Task LoadResultsAsync()
        {
            // Get last 3 results (assuming full assessment)
            var results = await _repository.GetLatestSessionResultsAsync(3);
            
            // Sort them back to chronological order for display if needed, or by module name
            // For now, list them.
            ModuleResults = new ObservableCollection<ModuleResult>(results.OrderBy(x => x.CompletedAt));

            // Calculate totals
            TotalScore = results.Sum(r => r.Score);
            TotalCorrect = results.Sum(r => r.CorrectAnswers);
            TotalWrong = results.Sum(r => r.WrongAnswers);
        }

        private void GoBack()
        {
            // Reset flow and go back to start
            _flowService.Reset();
        }
    }
}
