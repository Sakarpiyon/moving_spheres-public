using System;
using MovingShpheres.Core;

namespace MovingShpheres.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public string selectedLanguage = AppConstants.DefaultLanguage;
        public bool soundEnabled = true;
        public bool hapticsEnabled = true;
        public string selectedBallId = "glass_marble";
        public string selectedSurfaceId = "ceramic_bowl";
        public string[] unlockedBallIds = { "glass_marble", "basketball", "steel_ball" };
        public string[] unlockedSurfaceIds = { "ceramic_bowl" };
    }
}

