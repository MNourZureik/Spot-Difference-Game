using SpotDifferenceGame.Enums;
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

namespace SpotDifferenceGame.GameUI
{
    /// <summary>
    /// Interaction logic for GameStartPage.xaml
    /// </summary>
    public partial class GameStartPage : Page
    {
        private readonly DifficultyLevelsEnum? level;
        private readonly GameModesEnum? mode;
        public GameStartPage(GameModesEnum? mode , DifficultyLevelsEnum? level)
        {
            InitializeComponent();
            this.mode = mode;
            this.level = level;
        }

    }
}
