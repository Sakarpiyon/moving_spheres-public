using MovingShpheres.Core;
using MovingShpheres.Localization;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class SettingsController : MonoBehaviour
    {
        public void SetLanguage(string languageCode)
        {
            var localization = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<LocalizationManager>() : null;
            if (localization != null)
            {
                localization.SetLanguage(languageCode);
            }
        }

        public void SetSoundEnabled(bool enabled)
        {
            var save = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<ISaveService>() : null;
            if (save == null)
            {
                return;
            }

            save.Data.soundEnabled = enabled;
            save.Save();
        }

        public void SetHapticsEnabled(bool enabled)
        {
            var save = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<ISaveService>() : null;
            if (save == null)
            {
                return;
            }

            save.Data.hapticsEnabled = enabled;
            save.Save();
        }
    }
}

