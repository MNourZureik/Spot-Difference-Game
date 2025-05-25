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
        private static readonly string baseURL = "D:\\Spot-Difference-Project\\";

        public static readonly Dictionary<DifficultyLevelsEnum, List<string>> Images = new Dictionary<DifficultyLevelsEnum, List<string>>
        {
            { DifficultyLevelsEnum.Easy, new List<string> { "/resources/assets/1/main.jpg", "/resources/assets/1/copy.jpg" } },
            { DifficultyLevelsEnum.Medium, new List<string> { "/Resources/assets/2/main.jpg", "/Resources/assets/2/copy.jpg" } },
            { DifficultyLevelsEnum.Hard, new List<string> { "/Resources/assets/3/main.jpg", "/Resources/assets/3/copy.jpg" } },
        };

        public static readonly Dictionary<string, string> voices = new Dictionary<string, string>
        {
            {"success", $"{baseURL}resources\\voices\\correct.mp3"},
            {"wrong", $"{baseURL}resources\\voices\\wrong.mp3"},
            {"tick", $"{baseURL}resources\\voices\\tick2.mp3"},
        };
    }
}
