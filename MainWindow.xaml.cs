using System;
using System.Windows;

namespace SpotDifferenceGame
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Navigate to GameMainPage
            MainFrame.Navigate(new Uri("GameUI/GameMainPage.xaml", UriKind.Relative));
        }
    }
}