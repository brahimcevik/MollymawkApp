using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Services;
using MollymawkApp.Core.Modules.Arithmetic;
using MollymawkApp.Core.Modules.Sequence;
using MollymawkApp.Core.Modules.Auditory;
using MollymawkApp.ViewModels;
using MollymawkApp.ViewModels.Modules;
using Microsoft.EntityFrameworkCore;
using MollymawkApp.Data;
using MollymawkApp.UI.Services;

namespace MollymawkApp.UI
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            Services = ConfigureServices();
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MollymawkApp.Core.Services.SimpleLogger.LogError("FATAL CRASH: Unhandled Exception", e.Exception);
            System.IO.File.WriteAllText("fatal_crash.txt", $"Time: {DateTime.Now}\nException: {e.Exception.Message}\n\nStack Trace:\n{e.Exception.StackTrace}");
            MessageBox.Show($"Fatal Error: {e.Exception.Message}", "Crash", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true; // Try to prevent immediate termination to show message
            Shutdown();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Data
            services.AddDbContext<MollymawkApp.Data.MollymawkDbContext>();
            services.AddScoped<IResultRepository, MollymawkApp.Data.Repositories.ResultRepository>();

            // Core Services
            services.AddSingleton<ITimerService, Services.WpfTimerService>();
            
            // Enhanced Scoring (supports both interfaces)
            services.AddSingleton<IEnhancedScoringService, EnhancedScoringEngine>();
            services.AddSingleton<IScoringService>(sp => sp.GetRequiredService<IEnhancedScoringService>());
            
            // Enhanced Audio Service with fallback
            services.AddSingleton<EnhancedWindowsAudioService>();
            services.AddSingleton<IAudioService>(sp =>
            {
                System.Diagnostics.Debug.WriteLine("App.xaml.cs: Creating IAudioService");
                MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: IAudioService factory started");
                
                var settings = sp.GetRequiredService<ISettingsService>();
                MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: SettingsService retrieved");
                
                var fallback = sp.GetRequiredService<EnhancedWindowsAudioService>();
                MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: EnhancedWindowsAudioService retrieved");
                
                // Check if Azure TTS should be used (load settings synchronously to avoid deadlock)
                try
                {
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Loading settings...");
                    settings.LoadSettingsAsync().ConfigureAwait(false).GetAwaiter().GetResult();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Settings loaded");
                }
                catch (Exception ex)
                {
                    MollymawkApp.Core.Services.SimpleLogger.LogError("App.xaml.cs: Settings load failed", ex);
                    // If loading fails, use fallback
                }
                
                if (settings.Settings.UseAzureTts && !string.IsNullOrEmpty(settings.Settings.AzureTtsApiKey))
                {
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Using Azure TTS");
                    var azureService = new AzureTtsService(fallback, settings.Settings);
                    azureService.Configure(settings.Settings.AzureTtsApiKey, settings.Settings.AzureTtsRegion);
                    return azureService;
                }
                
                MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Using Windows TTS fallback");
                return fallback;
            });
            
            services.AddSingleton<ITestFlowService, TestFlowService>();
            services.AddSingleton<ISettingsService, FileSettingsService>();
            services.AddTransient<IQuestionGenerator<ArithmeticQuestion>, ArithmeticQuestionGenerator>();
            services.AddTransient<IQuestionGenerator<NumberSequenceQuestion>, NumberSequenceQuestionGenerator>();
            
            // Enhanced Auditory Question Generator
            services.AddTransient<AdaptiveAuditoryQuestionGenerator>();
            services.AddTransient<IQuestionGenerator<AuditoryQuestion>>(sp =>
            {
                MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Creating AdaptiveAuditoryQuestionGenerator");
                return sp.GetRequiredService<AdaptiveAuditoryQuestionGenerator>();
            });

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<ArithmeticViewModel>();
            services.AddTransient<NumberSequenceViewModel>();
            services.AddTransient<AuditoryViewModel>();
            services.AddTransient<EnhancedAuditoryViewModel>(sp =>
            {
                try
                {
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Creating EnhancedAuditoryViewModel - Starting DI resolution");
                    
                    var generator = sp.GetRequiredService<AdaptiveAuditoryQuestionGenerator>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Generator resolved");
                    
                    var timer = sp.GetRequiredService<ITimerService>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Timer resolved");
                    
                    var scoring = sp.GetRequiredService<IEnhancedScoringService>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Scoring resolved");
                    
                    var repository = sp.GetRequiredService<IResultRepository>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: Repository resolved");
                    
                    var audioService = sp.GetRequiredService<IAudioService>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: AudioService resolved");
                    
                    var flowService = sp.GetRequiredService<ITestFlowService>();
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: FlowService resolved");
                    
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: All dependencies resolved, creating EnhancedAuditoryViewModel");
                    var vm = new EnhancedAuditoryViewModel(generator, timer, scoring, repository, audioService, flowService);
                    MollymawkApp.Core.Services.SimpleLogger.Log("App.xaml.cs: EnhancedAuditoryViewModel created successfully");
                    return vm;
                }
                catch (Exception ex)
                {
                    MollymawkApp.Core.Services.SimpleLogger.LogError("App.xaml.cs: Failed to create EnhancedAuditoryViewModel", ex);
                    throw;
                }
            });
            services.AddTransient<ResultsViewModel>();
            services.AddTransient<SettingsViewModel>();

            // UI
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Ensure DB created
                using (var scope = Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<MollymawkApp.Data.MollymawkDbContext>();
                    await db.Database.EnsureCreatedAsync();
                }

                var mainWindow = Services.GetRequiredService<MainWindow>();
                mainWindow.DataContext = Services.GetRequiredService<MainViewModel>();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText("startup_error.txt", $"Startup Error: {ex.Message}\n\n{ex.StackTrace}");
                MessageBox.Show($"Startup Error: {ex.Message}\n\n{ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
