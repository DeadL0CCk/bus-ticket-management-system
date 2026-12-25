using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusTicketingSystem.Forms
{
    /// <summary>
    /// Counts failed tries on a form. After too many failures, it disables the given controls
    /// for a short time and shows a countdown in a label.
    /// The caller supplies the Timer control from the form designer.
    /// The state is kept per key, so it survives closing and reopening the form.
    /// </summary>
    public sealed class LockoutHelper
    {
        public const int MaxFailedAttempts = 5;
        public const int LockoutSeconds = 30;

        private static readonly Dictionary<string, int> FailedAttempts = new();
        private static readonly Dictionary<string, DateTime> LockedUntil = new();

        private readonly string _key;
        private readonly Label _messageLabel;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Control[] _controls;

        public LockoutHelper(
            string key,
            Label messageLabel,
            System.Windows.Forms.Timer timer,
            params Control[] controlsToDisable)
        {
            _key = key;
            _messageLabel = messageLabel;
            _timer = timer;
            _controls = controlsToDisable;

            if (IsLocked)
            {
                StartLockoutUi();
            }
            else
            {
                _messageLabel.Visible = false;
            }
        }

        public bool IsLocked =>
            LockedUntil.TryGetValue(_key, out DateTime until) && DateTime.UtcNow < until;

        public void RecordFailure()
        {
            if (IsLocked)
            {
                return;
            }

            FailedAttempts.TryGetValue(_key, out int count);
            count++;
            FailedAttempts[_key] = count;

            if (count >= MaxFailedAttempts)
            {
                FailedAttempts[_key] = 0;
                LockedUntil[_key] = DateTime.UtcNow.AddSeconds(LockoutSeconds);
                StartLockoutUi();
            }
        }

        public void RecordSuccess()
        {
            FailedAttempts.Remove(_key);
            LockedUntil.Remove(_key);
        }

        /// <summary>
        /// Called by the form's timer Tick handler. Updates the countdown,
        /// or unlocks the form when the time is over.
        /// </summary>
        public void Tick()
        {
            if (IsLocked)
            {
                UpdateLabel();
                return;
            }

            _timer.Stop();
            _messageLabel.Visible = false;

            foreach (Control control in _controls)
            {
                control.Enabled = true;
            }
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private void StartLockoutUi()
        {
            foreach (Control control in _controls)
            {
                control.Enabled = false;
            }

            _messageLabel.Visible = true;
            UpdateLabel();
            _timer.Start();
        }

        private void UpdateLabel()
        {
            int secondsLeft = (int)Math.Ceiling((LockedUntil[_key] - DateTime.UtcNow).TotalSeconds);
            secondsLeft = Math.Max(1, secondsLeft);
            string unit = secondsLeft == 1 ? "second" : "seconds";
            _messageLabel.Text = $"Too many failed tries. Wait {secondsLeft} {unit}.";
        }
    }
}
