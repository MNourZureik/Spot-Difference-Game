using SpotDifferenceGame.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotDifferenceGame.Constants
{
    public static class AppConstants
    {
        public static readonly Dictionary<DifficultyLevelsEnum, List<string>> Images = new Dictionary<DifficultyLevelsEnum, List<string>>
        {
            { DifficultyLevelsEnum.Easy, new List<string> { "/resources/assets/1/main.jpg", "/resources/assets/1/copy.jpg" } },
            { DifficultyLevelsEnum.Medium, new List<string> { "/Resources/assets/2/main.jpg", "/Resources/assets/2/copy.jpg" } },
            { DifficultyLevelsEnum.Hard, new List<string> { "/Resources/assets/3/main.jpg", "/Resources/assets/3/copy.jpg" } },
        };

    }
}
