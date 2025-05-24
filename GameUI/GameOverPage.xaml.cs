using System.Windows;
using System.Windows.Controls;

namespace SpotDifferenceGame.GameUI
{
    public partial class GameOverPage : Page
    {
        public GameOverPage(string title)
        {
            InitializeComponent();
            txtTitle.Text = title;
        }

        private void Retry_Click(object sender, RoutedEventArgs e)
        {
            Frame frame = (Frame)Application.Current.MainWindow.Content;

            var gamePage = new GameMainPage();
            frame.Navigate(gamePage);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}