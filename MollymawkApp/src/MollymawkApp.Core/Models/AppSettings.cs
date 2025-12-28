namespace MollymawkApp.Core.Models
{
    public class AppSettings
    {
        public bool IsDarkTheme { get; set; } = true;
        public int ArithmeticQuestionCount { get; set; } = 5;
        public int NumberSequenceQuestionCount { get; set; } = 5;
        public int AuditoryQuestionCount { get; set; } = 5;

        // Times in seconds
        public int ArithmeticTimeLimit { get; set; } = 10;
        public int NumberSequenceTimeLimit { get; set; } = 10;
        public int AuditoryTimeLimit { get; set; } = 10;

        public int TTSRate { get; set; } = 0; // -10 to 10

        // Azure TTS Configuration
        public string AzureTtsApiKey { get; set; } = string.Empty;
        public string AzureTtsRegion { get; set; } = string.Empty;
        public string PreferredVoice { get; set; } = "en-US-AriaNeural";
        public bool EnableBackgroundNoise { get; set; } = false;
        public bool UseAzureTts { get; set; } = false; // Toggle between Azure and Windows TTS
    }
}
