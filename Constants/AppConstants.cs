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
            { DifficultyLevelsEnum.Easy, new List<string> { "/resources/images/easy1.jpg", "/resources/images/easy2.jpg" } },
            { DifficultyLevelsEnum.Medium, new List<string> { "/Resources/Images/medium1.png", "/Resources/Images/medium2.png" } },
            { DifficultyLevelsEnum.Hard, new List<string> { "/Resources/Images/hard1.png", "/Resources/Images/hard2.png" } },
        };

    }
}
