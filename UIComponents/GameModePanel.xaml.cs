using System.Windows.Controls;
using System.Windows;
using SpotDifferenceGame.Enums;

namespace SpotDifferenceGame.UIComponents
{
    /// <summary>
    /// Interaction logic for GameModePanel.xaml
    /// </summary>
    public partial class GameModePanel : UserControl
    {
        public GameModePanel()
        {
            InitializeComponent();
        }

        public GameModesEnum? SelectedMode;

        private void onModeClick(object sender, RoutedEventArgs e)
        {
            RadioButton selectedRadio = sender as RadioButton;

            if (selectedRadio != null && selectedRadio.IsChecked == true)
            {
                if (selectedRadio.Content.ToString() == "Attempts Mode") SelectedMode = GameModesEnum.AttemptsNumberMode;
                if (selectedRadio.Content.ToString() == "Timer Mode") SelectedMode = GameModesEnum.TimerMode;
            }
        }
    }
}
