using MovingShpheres.Core;
using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        public void StartExperience()
        {
            SceneLoader.Load(AppConstants.ExperienceSceneName);
        }
    }
}

