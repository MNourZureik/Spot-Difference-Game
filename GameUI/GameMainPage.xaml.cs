using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SpotDifferenceGame.Enums;
using SpotDifferenceGame.UIComponents;

namespace SpotDifferenceGame.GameUI
{
    /// <summary>
    /// Interaction logic for GameMainPage.xaml
    /// </summary>
    public partial class GameMainPage : Page
    {
        public GameMainPage()
        {
            InitializeComponent();
        }
        private void OnStartGameClick(object sender, RoutedEventArgs e)
        {
            GameModePanel modePanel = FindVisualChild<GameModePanel>(this);
            if (modePanel == null)
            {
                return;
            }

            LevelSelectorPanel levelPanel = FindVisualChild<LevelSelectorPanel>(this);
            if (levelPanel == null)
            {
                return;
            }

            GameModesEnum? gameMode = modePanel.SelectedMode;
            DifficultyLevelsEnum? difficultyLevel = levelPanel.SelectedLevel;

            if (gameMode == null)
            {
                MessageBox.Show("Please Select Game Mode" , "Warning !" , MessageBoxButton.OK  ,MessageBoxImage.Warning);
            }
            else if (difficultyLevel == null) 
            {
                MessageBox.Show("Please Select Level", "Warning !", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else NavigateToGameStartPage(gameMode, difficultyLevel);
        }
        private void NavigateToGameStartPage(GameModesEnum? mode, DifficultyLevelsEnum? level)
        {
            Frame frame = (Frame)Application.Current.MainWindow.Content;

            if (frame == null)
                return;

            switch (level)
            {
                case DifficultyLevelsEnum.Easy:
                case DifficultyLevelsEnum.Medium:
                case DifficultyLevelsEnum.Hard:
                    frame.Navigate(new GameStartPage(mode, level , "" , ""));
                    break;
                case DifficultyLevelsEnum.Custom:
                    frame.Navigate(new CustomSetupPage(mode , level));
                    break;
                default:
                    MessageBox.Show("Please select a difficulty level.");
                    break;
            }
        }

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                {
                    return result;
                }

                T childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null)
                {
                    return childOfChild;
                }
            }
            return null;
        }
    }
}
