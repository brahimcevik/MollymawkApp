using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using MollymawkApp.Core.Interfaces;
using MollymawkApp.Core.Models;

namespace MollymawkApp.Core.Services
{
    public class FileSettingsService : ISettingsService
    {
        private const string FileName = "settings.json";
        private readonly string _filePath;

        public AppSettings Settings { get; private set; }

        public FileSettingsService()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);
            Settings = new AppSettings(); // Defaults
        }

        public Task LoadSettingsAsync()
        {
            return Task.Run(async () =>
            {
                if (!File.Exists(_filePath))
                {
                    Settings = new AppSettings();
                    return;
                }

                try
                {
                    using var stream = File.OpenRead(_filePath);
                    Settings = await JsonSerializer.DeserializeAsync<AppSettings>(stream).ConfigureAwait(false);
                }
                catch
                {
                    Settings = new AppSettings(); // Fallback to default on error
                }
            });
        }

        public async Task SaveSettingsAsync()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                using var stream = File.Create(_filePath);
                await JsonSerializer.SerializeAsync(stream, Settings, options).ConfigureAwait(false);
            }
            catch
            {
                // Ignore save errors for simple MVP
            }
        }
    }
}
