using System;

namespace MollymawkApp.Core.Interfaces
{
    public interface ITimerService
    {
        event EventHandler Tick;
        event EventHandler TimeExpired;
        
        TimeSpan CurrentTime { get; }
        TimeSpan Duration { get; }
        bool IsRunning { get; }

        void Start(TimeSpan duration);
        void Stop();
        void Pause();
        void Reset();
    }
}
