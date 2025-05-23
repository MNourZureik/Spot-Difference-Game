using SpotDifferenceGame.Enums;
using SpotDifferenceGame.UIComponents;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SpotDifferenceGame.GameUI
{
    public partial class GameStartPage : Page
    {
        private readonly GameModesEnum? _mode;
        private readonly DifficultyLevelsEnum? _level;

        public string FirstImagePath { get; set; }
        public string  SecondImagePath { get; set; }
        public GameModesEnum? Mode { get; }
        public DifficultyLevelsEnum? Level { get; }

        // Reference to ImagePairControl
        private ImagePairControl ImagePairControl => FindVisualChild<ImagePairControl>(this);

        public GameStartPage(GameModesEnum? mode, DifficultyLevelsEnum? level , string firstImagePath, string secondImagePath)
        {
            InitializeComponent();
            FirstImagePath = firstImagePath;
            SecondImagePath = secondImagePath;
            _mode = mode;
            _level = level;

            if (mode.HasValue && level.HasValue)
            {
                string levelStr = level.Value.ToString();
                string modeStr = mode.Value.ToString();
                int diffCount = gameInfoPanel.GetDiffCount(level.Value);
                string timeOrAttempts = mode == GameModesEnum.TimerMode
                    ? $"{gameInfoPanel.GetTimeLimit(level.Value)} min"
                    : $"{gameInfoPanel.GetAttemptLimit(level.Value)} attempts";

                gameInfoPanel.SetValues(level, mode ,diffCount, timeOrAttempts);

                // Store the values temporarily
                Mode = mode;
                Level = level;

                // Bind the DataContext
                DataContext = this;

                // Call after InitializeComponent()
                LoadImages();
            }
        }

        private void LoadImages()
        {
            if (imagePairControl == null || !Level.HasValue)
                return;

            if (Level == DifficultyLevelsEnum.Custom &&
                !string.IsNullOrEmpty(FirstImagePath) &&
                !string.IsNullOrEmpty(SecondImagePath))
            {
                imagePairControl.firstPath = FirstImagePath;
                imagePairControl.secondPath = SecondImagePath;
                imagePairControl.Level = DifficultyLevelsEnum.Custom;
            }
            else if (Level.HasValue)
            {
                imagePairControl.Level = Level.Value;
            }
        }


        // Helper method to find child control
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                    return result;

                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }
    }
}