using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Haptics
{
    public sealed class HapticService : IHapticService
    {
        private readonly ISaveService saveService;

        public HapticService(ISaveService saveService)
        {
            this.saveService = saveService;
        }

        public void PlayLight()
        {
            PlayImpact(0.2f);
        }

        public void PlayImpact(float intensity)
        {
            if (saveService != null && !saveService.Data.hapticsEnabled)
            {
                return;
            }

            Handheld.Vibrate();
        }
    }
}

