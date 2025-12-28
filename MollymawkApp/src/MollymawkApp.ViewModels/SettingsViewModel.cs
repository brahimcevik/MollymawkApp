using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly ISettingsService _settingsService;

        [ObservableProperty]
        private int _arithmeticTimeLimit;

        [ObservableProperty]
        private int _numberSequenceTimeLimit;

        [ObservableProperty]
        private int _auditoryTimeLimit;

        [ObservableProperty]
        private bool _useAzureTts;

        [ObservableProperty]
        private string _azureTtsApiKey;

        [ObservableProperty]
        private string _azureTtsRegion;

        [ObservableProperty]
        private string _preferredVoice;

        [ObservableProperty]
        private bool _enableBackgroundNoise;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public SettingsViewModel(ISettingsService settingsService)
        {
            _settingsService = settingsService;
            Title = "Settings";
            SaveCommand = new RelayCommand(async () => await SaveAsync());
            CancelCommand = new RelayCommand(Cancel);
        }

        public async Task LoadAsync()
        {
            await _settingsService.LoadSettingsAsync();
            var s = _settingsService.Settings;
            
            ArithmeticTimeLimit = s.ArithmeticTimeLimit;
            NumberSequenceTimeLimit = s.NumberSequenceTimeLimit;
            AuditoryTimeLimit = s.AuditoryTimeLimit;
            
            // Azure TTS Settings
            UseAzureTts = s.UseAzureTts;
            AzureTtsApiKey = s.AzureTtsApiKey ?? string.Empty;
            AzureTtsRegion = s.AzureTtsRegion ?? string.Empty;
            PreferredVoice = s.PreferredVoice ?? "en-US-AriaNeural";
            EnableBackgroundNoise = s.EnableBackgroundNoise;
        }

        private async Task SaveAsync()
        {
            var s = _settingsService.Settings;
            s.ArithmeticTimeLimit = ArithmeticTimeLimit;
            s.NumberSequenceTimeLimit = NumberSequenceTimeLimit;
            s.AuditoryTimeLimit = AuditoryTimeLimit;
            
            // Azure TTS Settings
            s.UseAzureTts = UseAzureTts;
            s.AzureTtsApiKey = AzureTtsApiKey ?? string.Empty;
            s.AzureTtsRegion = AzureTtsRegion ?? string.Empty;
            s.PreferredVoice = PreferredVoice ?? "en-US-AriaNeural";
            s.EnableBackgroundNoise = EnableBackgroundNoise;

            await _settingsService.SaveSettingsAsync();
            
            // Navigate back? For now we might need a navigation service event or similar.
            // But since strict mvvm, we can just show a message or use an event.
        }

        private void Cancel()
        {
            // Reload
             _ = LoadAsync();
        }
    }
}
