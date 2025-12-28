using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.ViewModels.Modules;
using MollymawkApp.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace MollymawkApp.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly IServiceProvider _services;
        private readonly ITestFlowService _flowService;

        [ObservableProperty]
        private BaseViewModel _currentView;

        public IRelayCommand NavigateToArithmeticCommand { get; }
        public IRelayCommand NavigateToSequenceCommand { get; }
        public IRelayCommand NavigateToAuditoryCommand { get; }
        public IRelayCommand NavigateToSettingsCommand { get; }
        public IRelayCommand StartFullAssessmentCommand { get; }

        public MainViewModel(IServiceProvider services, ITestFlowService flowService)
        {
            _services = services;
            _flowService = flowService;
            Title = "Mollymawk Assessment System";
            
            NavigateToArithmeticCommand = new RelayCommand(NavigateToArithmetic);
            NavigateToSequenceCommand = new RelayCommand(NavigateToSequence);
            NavigateToAuditoryCommand = new RelayCommand(NavigateToAuditory);
            NavigateToSettingsCommand = new RelayCommand(NavigateToSettings);
            StartFullAssessmentCommand = new RelayCommand(StartFullAssessment);

            _flowService.ModuleChanged += OnModuleChanged;

            // Default
            NavigateToArithmetic();
        }

        private void StartFullAssessment()
        {
            _flowService.StartAssessment();
        }

        private void OnModuleChanged(object sender, Core.Interfaces.AssessmentModule module)
        {
            // Use Application.Current.Dispatcher to ensure UI thread update if coming from background
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                switch (module)
                {
                    case Core.Interfaces.AssessmentModule.Arithmetic:
                        NavigateToArithmetic();
                        break;
                    case Core.Interfaces.AssessmentModule.NumberSequence:
                        NavigateToSequence();
                        break;
                    case Core.Interfaces.AssessmentModule.AuditoryMemory:
                        NavigateToAuditory();
                        break;
                    case Core.Interfaces.AssessmentModule.Completed:
                         NavigateToResults();
                        break;
                }
            });
        }

        private void NavigateToArithmetic()
        {
            CurrentView = _services.GetRequiredService<ArithmeticViewModel>();
        }

        private void NavigateToSequence()
        {
            CurrentView = _services.GetRequiredService<NumberSequenceViewModel>();
        }

        private void NavigateToAuditory()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("MainViewModel: NavigateToAuditory started");
                MollymawkApp.Core.Services.SimpleLogger.Log("MainViewModel: NavigateToAuditory - Getting EnhancedAuditoryViewModel from DI");
                
                // Use enhanced auditory view model for professional assessment
                var viewModel = _services.GetRequiredService<EnhancedAuditoryViewModel>();
                MollymawkApp.Core.Services.SimpleLogger.Log("MainViewModel: EnhancedAuditoryViewModel retrieved successfully");
                
                CurrentView = viewModel;
                MollymawkApp.Core.Services.SimpleLogger.Log("MainViewModel: CurrentView set to EnhancedAuditoryViewModel");
            }
            catch (Exception ex)
            {
                MollymawkApp.Core.Services.SimpleLogger.LogError("MainViewModel: NavigateToAuditory failed", ex);
                throw;
            }
        }

        private async void NavigateToResults()
        {
            var vm = _services.GetRequiredService<ResultsViewModel>();
            await vm.LoadResultsAsync();
            CurrentView = vm;
        }

        private async void NavigateToSettings()
        {
            try
            {
                MollymawkApp.Core.Services.SimpleLogger.Log("MainViewModel: NavigateToSettings started");
                var vm = _services.GetRequiredService<SettingsViewModel>();
                await vm.LoadAsync();
                CurrentView = vm;
                MollymawkApp.Core.Services.SimpleLogger.Log("MainViewModel: NavigateToSettings completed");
            }
            catch (Exception ex)
            {
                MollymawkApp.Core.Services.SimpleLogger.LogError("MainViewModel: NavigateToSettings failed", ex);
                // System.Windows.MessageBox.Show($"Navigation Error: {ex.Message}", "Error");
            }
        }
    }
}
