using System;
using System.IO;

namespace MollymawkApp.Core.Services
{
    public static class SimpleLogger
    {
        private static readonly string LogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.log");
        private static readonly object LockObject = new object();

        public static void Log(string message)
        {
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
            
            // Write to debug output
            System.Diagnostics.Debug.WriteLine(logMessage);
            
            // Write to file
            try
            {
                lock (LockObject)
                {
                    File.AppendAllText(LogFile, logMessage + Environment.NewLine);
                }
            }
            catch
            {
                // Ignore file write errors
            }
        }

        public static void LogError(string message, Exception ex = null)
        {
            var errorMessage = $"[ERROR] {message}";
            if (ex != null)
            {
                errorMessage += $"\nException: {ex.GetType().Name}: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                errorMessage += $"\nStackTrace: {ex.StackTrace}";
            }
            Log(errorMessage);
        }
    }
}

