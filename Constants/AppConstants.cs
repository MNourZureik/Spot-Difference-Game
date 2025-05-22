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
        public const string baseUrl = "/Resources/Images/";


        public static readonly Dictionary<DifficultyLevelsEnum, List<string>> Images = new Dictionary<DifficultyLevelsEnum, List<string>>
        {
            // enter the images manualy :
            { DifficultyLevelsEnum.Easy, new List<string> { $"{baseUrl}easy1.png", $"{baseUrl}easy2.png" } },
            { DifficultyLevelsEnum.Medium, new List<string>  { $"{baseUrl}medium1.png", $"{baseUrl}medium2.png" } },
            { DifficultyLevelsEnum.Hard, new List<string>  { $"{baseUrl}hard1.png", $"{baseUrl}hard2.png" } },
        };

    }
}
