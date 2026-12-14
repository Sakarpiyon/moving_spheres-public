using MovingShpheres.Audio;
using MovingShpheres.Monetization;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Surfaces
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Surface Definition")]
    public sealed class SurfaceDefinition : ScriptableObject
    {
        public string id;
        public string localizationKey;
        public GameObject prefab;
        public PhysicsMaterial physicsMaterial;
        public Material visualMaterial;
        public SurfaceAudioProfile audioProfile;
        public SurfaceUnlockState unlockState;

        public bool IsUnlocked(ISaveService saveService, IEntitlementService entitlementService)
        {
            switch (unlockState)
            {
                case SurfaceUnlockState.Free:
                    return true;

                case SurfaceUnlockState.PremiumPlaceholder:
                    return entitlementService != null && entitlementService.HasEntitlement(id);

                default:
                    return IsInUnlockedIds(saveService);
            }
        }

        private bool IsInUnlockedIds(ISaveService saveService)
        {
            if (saveService == null || saveService.Data == null || saveService.Data.unlockedSurfaceIds == null)
            {
                return false;
            }

            var unlockedIds = saveService.Data.unlockedSurfaceIds;
            for (int i = 0; i < unlockedIds.Length; i++)
            {
                if (unlockedIds[i] == id)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
