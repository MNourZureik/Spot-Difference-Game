using Microsoft.Win32;
using SpotDifferenceGame.Enums;
using SpotDifferenceGame.GameUI;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace SpotDifferenceGame.UIComponents
{
    
    public partial class CustomSetupPage : UserControl
    {
        private readonly GameModesEnum? _mode;
        private readonly DifficultyLevelsEnum? _level;

        public string FirstImagePath { get; set; }
        public string SecondImagePath { get; set; }

        public CustomSetupPage(GameModesEnum? mode , DifficultyLevelsEnum? level)
        {
            InitializeComponent();
            _mode = mode;
            _level = level;
        }

        private void OnFirstImageClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    FirstImagePath = dialog.FileName;
                    MessageBox.Show("First image selected.", "Uploading Success !", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                catch (Exception)
                {
                    MessageBox.Show("Error Uploading !", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }

        private void OnSecondImageClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    SecondImagePath = dialog.FileName;
                    MessageBox.Show("Second image selected.", "Uploading Success !", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                catch (Exception)
                {
                    MessageBox.Show("Error Uploading !", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }

        private void OnStartGameClick(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrEmpty(FirstImagePath) || string.IsNullOrEmpty(SecondImagePath))
            {
                MessageBox.Show("Please select both images before starting.");
                return;
            }

            // Make sure no leftover timers are running
            var mainWindow = Application.Current.MainWindow as MainWindow;
            var frame = mainWindow?.MainFrame;
            frame?.Navigate(new GameStartPage(_mode, _level, FirstImagePath, SecondImagePath));
        }

    }
}