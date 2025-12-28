using System;
using System.Threading.Tasks;

namespace MollymawkApp.Core.Interfaces
{
    /// <summary>
    /// Professional audio service interface for text-to-speech with advanced features.
    /// Supports cloud TTS (Azure/OpenAI/Google) with fallback to local TTS.
    /// </summary>
    public interface IAudioService
    {
        /// <summary>
        /// Event fired when audio playback completes.
        /// </summary>
        event EventHandler AudioCompleted;

        /// <summary>
        /// Event fired when audio playback starts.
        /// </summary>
        event EventHandler AudioStarted;

        /// <summary>
        /// Speaks the given text asynchronously.
        /// </summary>
        Task SpeakAsync(string text);

        /// <summary>
        /// Stops any currently playing audio.
        /// </summary>
        void Stop();

        /// <summary>
        /// Sets the speech rate (-10 to 10, where 0 is normal speed).
        /// </summary>
        void SetRate(double rate);

        /// <summary>
        /// Sets the voice to use (voice name depends on TTS provider).
        /// </summary>
        void SetVoice(string voiceName);

        /// <summary>
        /// Enables or disables background noise (e.g., radio static).
        /// </summary>
        void EnableBackgroundNoise(bool enable);

        /// <summary>
        /// Gets whether audio is currently playing.
        /// </summary>
        bool IsPlaying { get; }

        /// <summary>
        /// Gets the current speech rate.
        /// </summary>
        double CurrentRate { get; }

        /// <summary>
        /// Gets the current voice name.
        /// </summary>
        string CurrentVoice { get; }
    }
}

