using SpotDifferenceGame.Enums;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SpotDifferenceGame.UIComponents
{
    public partial class GameInfoPanel : UserControl
    {
        // DependencyProperty for Mode
        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.Register("Mode", typeof(GameModesEnum?), typeof(GameInfoPanel), new PropertyMetadata(null, OnModeChanged));

        public static readonly DependencyProperty LevelProperty =
            DependencyProperty.Register("Level", typeof(DifficultyLevelsEnum?), typeof(GameInfoPanel), new PropertyMetadata(null, OnLevelChanged));

        public GameModesEnum? Mode
        {
            get { return (GameModesEnum?)GetValue(ModeProperty); }
            set { SetValue(ModeProperty, value); }
        }

        public DifficultyLevelsEnum? Level
        {
            get { return (DifficultyLevelsEnum?)GetValue(LevelProperty); }
            set { SetValue(LevelProperty, value); }
        }

        private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameInfoPanel)d).UpdateDisplay();
        }

        private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameInfoPanel)d).UpdateDisplay();
        }

        private DispatcherTimer _timer;
        private int _timeLeft; // In seconds
        public GameInfoPanel()
        {
            InitializeComponent();
        }
        public void SetValues(DifficultyLevelsEnum? level, GameModesEnum? mode, int diffCount, string timeOrAttempts)
        {
            txtLevel.Text = level.Value.ToString();
            if(DifficultyLevelsEnum.Custom != level)
            {
                txtDiffs.Text = diffCount.ToString();
                txtTimeOrAttempts.Text = timeOrAttempts;

                if (mode == GameModesEnum.TimerMode)
                {
                    int initialTime = GetTimeLimit((DifficultyLevelsEnum)level);

                    _timeLeft = initialTime * 60; // Convert minutes to seconds
                    _timer = new DispatcherTimer();
                    _timer.Interval = TimeSpan.FromSeconds(1);
                    _timer.Tick += Timer_Tick;
                    _timer.Start();
                }
                else if (mode == GameModesEnum.AttemptsNumberMode)
                {
                    int attempts = GetAttemptLimit((DifficultyLevelsEnum)level);
                    txtTimeOrAttempts.Text = $"  Attempts : {attempts} attempts";
                }
            }
            else txtDiffs.Text = "custom diffs";
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_timeLeft > 0)
            {
                _timeLeft--;
                int minutes = _timeLeft / 60;
                int seconds = _timeLeft % 60;
                txtTimeOrAttempts.Text = $"  Time : {minutes}:{seconds:D2}";
            }
            else
            {
                _timer.Stop();
                txtTimeOrAttempts.Text = "Time's up!";
            }
        }
        public void UpdateDisplay()
        {
            if (!Mode.HasValue || !Level.HasValue) return;

            txtLevel.Text = Level.Value.ToString();

            int diffCount = GetDiffCount(Level.Value);
            txtDiffs.Text = diffCount.ToString();

            if (Mode == GameModesEnum.TimerMode)
            {
                int time = GetTimeLimit(Level.Value);
                txtTimeOrAttempts.Text = $"  Time : {time} min";
            }
            else if (Mode == GameModesEnum.AttemptsNumberMode)
            {
                int attempts = GetAttemptLimit(Level.Value);
                txtTimeOrAttempts.Text = $"  Attempts : {attempts} attempts";
            }
        }

        public int GetDiffCount(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 3;
                case DifficultyLevelsEnum.Medium: return 5;
                case DifficultyLevelsEnum.Hard: return 7;
                default: return 0;
            }
        }

        public int GetTimeLimit(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 1;
                case DifficultyLevelsEnum.Medium: return 2;
                case DifficultyLevelsEnum.Hard: return 3;
                default: return 0;
            }
        }

        public int GetAttemptLimit(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 3;
                case DifficultyLevelsEnum.Medium: return 5;
                case DifficultyLevelsEnum.Hard: return 7;
                default: return 0;
            }
        }
    }
}