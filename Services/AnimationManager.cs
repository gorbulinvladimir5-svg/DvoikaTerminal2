namespace DvoikaTerminal2.Services
{
    public class AnimationManager
    {
        private readonly ProgressBar _progressBar;
        private readonly System.Windows.Forms.Timer _timer;
        private int _value;

        public AnimationManager(ProgressBar progressBar, System.Windows.Forms.Timer timer)
        {
            _progressBar = progressBar;
            _timer = timer;
            _timer.Interval = 70;
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _value += 5;
            if (_value >= 100)
            {
                _value = 100;
                _progressBar.Value = 100;
                _timer.Stop();
            }
            else
            {
                _progressBar.Value = _value;
            }
        }

        public void StartProgress()
        {
            _value = 0;
            _progressBar.Value = 0;
            _progressBar.Visible = true;
            _timer.Start();
        }

        public void StopProgress()
        {
            _timer.Stop();
            _progressBar.Value = 0;
            _progressBar.Visible = false;
        }

        public bool IsRunning => _timer.Enabled;
    }
}