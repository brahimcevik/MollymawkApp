using System;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Services
{
    /// <summary>
    /// Legacy Windows Audio Service for backward compatibility.
    /// Use EnhancedWindowsAudioService for new implementations.
    /// </summary>
    [Obsolete("Use EnhancedWindowsAudioService instead")]
    public class WindowsAudioService : IAudioService
    {
        private readonly SpeechSynthesizer _synthesizer;
        private double _rate = 0.0;
        private string _voiceName = string.Empty;

        public event EventHandler AudioCompleted;
        public event EventHandler AudioStarted;

        public bool IsPlaying { get; private set; }
        public double CurrentRate => _rate;
        public string CurrentVoice => _voiceName;

        public WindowsAudioService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            _synthesizer.SpeakCompleted += OnSpeakCompleted;
        }

        public async Task SpeakAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            IsPlaying = true;
            AudioStarted?.Invoke(this, EventArgs.Empty);

            if (Math.Abs(_rate) > 0.01)
            {
                _synthesizer.Rate = (int)Math.Clamp(_rate, -10, 10);
            }

            if (!string.IsNullOrEmpty(_voiceName))
            {
                try
                {
                    _synthesizer.SelectVoice(_voiceName);
                }
                catch
                {
                    // Voice not found, use default
                }
            }

            _synthesizer.SpeakAsync(text);

            // Estimate duration
            var wordCount = text.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            var estimatedDuration = Math.Max(500, wordCount * 150 + 500);
            
            await Task.Delay(estimatedDuration);
            await Task.Delay(200);
            
            IsPlaying = false;
            AudioCompleted?.Invoke(this, EventArgs.Empty);
        }

        public void Stop()
        {
            _synthesizer.SpeakAsyncCancelAll();
            IsPlaying = false;
        }

        public void SetRate(double rate)
        {
            _rate = Math.Clamp(rate, -10, 10);
        }

        public void SetVoice(string voiceName)
        {
            _voiceName = voiceName ?? string.Empty;
        }

        public void EnableBackgroundNoise(bool enable)
        {
            // Not supported in legacy implementation
        }

        private void OnSpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            IsPlaying = false;
            AudioCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
