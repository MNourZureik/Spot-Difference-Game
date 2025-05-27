using System.Windows;

namespace SpotDifferenceGame.GameUI
{
    public partial class GameResultDialog : Window
    {
        public bool IsRetry { get; private set; } = false;

        public GameResultDialog(string message)
        {
            InitializeComponent();
            txtResultMessage.Text = message;
        }

        private void Retry_Click(object sender, RoutedEventArgs e)
        {
            IsRetry = true;
            this.DialogResult = true;
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            IsRetry = false;
            this.DialogResult = false;
            this.Close();
        }
    }
}