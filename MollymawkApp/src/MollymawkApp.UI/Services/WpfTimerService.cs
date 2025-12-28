using System;
using System.Windows.Threading;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.UI.Services
{
    public class WpfTimerService : ITimerService
    {
        private readonly DispatcherTimer _timer;
        private TimeSpan _targetDuration;
        private DateTime _startTime;
        private TimeSpan _remainingPauseTime;

        public event EventHandler Tick;
        public event EventHandler TimeExpired;

        public bool IsRunning => _timer.IsEnabled;

        public TimeSpan CurrentTime 
        {
            get
            {
                if (!IsRunning) return _targetDuration; // Simplified
                var elapsed = DateTime.Now - _startTime;
                var remaining = _targetDuration - elapsed;
                return remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining; 
            }
        }

        public TimeSpan Duration => _targetDuration;

        public WpfTimerService()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Tick += OnTimerTick;
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
             Tick?.Invoke(this, EventArgs.Empty);

             if (CurrentTime <= TimeSpan.Zero)
             {
                 Stop();
                 TimeExpired?.Invoke(this, EventArgs.Empty);
             }
        }

        public void Start(TimeSpan duration)
        {
            _targetDuration = duration;
            _startTime = DateTime.Now;
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        public void Pause()
        {
            _timer.Stop();
        }

        public void Reset()
        {
            _timer.Stop();
        }
    }
}
