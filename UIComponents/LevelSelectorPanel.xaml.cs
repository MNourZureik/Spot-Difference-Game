using SpotDifferenceGame.Enums;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SpotDifferenceGame.UIComponents
{
    /// <summary>
    /// Interaction logic for LevelSelectorPanel.xaml
    /// </summary>
    public partial class LevelSelectorPanel : UserControl
    {
        public LevelSelectorPanel()
        {
            InitializeComponent();
        }
        public DifficultyLevelsEnum? SelectedLevel;

        private void OnLevelSelected(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn)) return;

            string level = (string)btn.Content;
            if (level == (string)level1.Content) SelectedLevel = DifficultyLevelsEnum.Easy;
            if (level == (string)level2.Content) SelectedLevel = DifficultyLevelsEnum.Medium;
            if (level == (string)level3.Content) SelectedLevel = DifficultyLevelsEnum.Hard;
            if (level == (string)level4.Content) SelectedLevel = DifficultyLevelsEnum.Custom;

            var levels = new[] { level1, level2, level3, level4 };

            foreach (var levelBtn in levels)
            {
                if (levelBtn == null) continue;

                if (levelBtn.Content.ToString() == level)
                {
                    if (levelBtn.Background == Brushes.Red)
                    {
                        levelBtn.Background = Brushes.Green;
                    }
                    else
                    {
                        levelBtn.Background =Brushes.Red;
                    }
                }
                else
                {
                    levelBtn.Background = Brushes.Green;
                }
            }
        }
    }
}
