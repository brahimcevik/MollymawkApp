using System;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Services
{
    /// <summary>
    /// Enhanced Windows Audio Service using System.Speech with async support and events.
    /// This is a fallback implementation when cloud TTS is unavailable.
    /// </summary>
    public class EnhancedWindowsAudioService : IAudioService
    {
        private readonly SpeechSynthesizer _synthesizer;
        private double _rate = 0.0;
        private string _voiceName = string.Empty;
        private bool _backgroundNoiseEnabled = false;

        public event EventHandler AudioCompleted;
        public event EventHandler AudioStarted;

        public bool IsPlaying { get; private set; }
        public double CurrentRate => _rate;
        public string CurrentVoice => _voiceName;

        public EnhancedWindowsAudioService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            
            // Subscribe to speak completed event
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

            // Apply rate if set
            if (Math.Abs(_rate) > 0.01)
            {
                _synthesizer.Rate = (int)Math.Clamp(_rate, -10, 10);
            }
            else
            {
                _synthesizer.Rate = 0;
            }

            // Apply voice if set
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

            // Note: System.Speech doesn't have true async completion events,
            // so we use SpeakAsync and estimate completion time
            _synthesizer.SpeakAsync(text);

            // Estimate duration: ~150ms per word + overhead
            var wordCount = text.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            var estimatedDuration = Math.Max(500, wordCount * 150 + 500);
            
            await Task.Delay(estimatedDuration);
            
            // Wait a bit more to ensure completion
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
            _backgroundNoiseEnabled = enable;
            // System.Speech doesn't support background noise mixing
            // This would need to be implemented with audio mixing libraries
        }

        private void OnSpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            IsPlaying = false;
            AudioCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}

