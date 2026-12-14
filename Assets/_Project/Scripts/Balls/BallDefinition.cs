using MovingShpheres.Audio;
using MovingShpheres.Haptics;
using MovingShpheres.Monetization;
using MovingShpheres.Physics;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Balls
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Ball Definition")]
    public sealed class BallDefinition : ScriptableObject
    {
        public string id;
        public string localizationKey;
        public GameObject prefab;
        public BallUnlockState unlockState;
        public PhysicsProfile physicsProfile;
        public BallAudioProfile audioProfile;
        public HapticProfile hapticProfile;

        public bool IsUnlocked(ISaveService saveService, IEntitlementService entitlementService)
        {
            switch (unlockState)
            {
                case BallUnlockState.Free:
                    return true;

                case BallUnlockState.PremiumPlaceholder:
                    return entitlementService != null && entitlementService.HasEntitlement(id);

                default:
                    return IsInUnlockedIds(saveService);
            }
        }

        private bool IsInUnlockedIds(ISaveService saveService)
        {
            if (saveService == null || saveService.Data == null || saveService.Data.unlockedBallIds == null)
            {
                return false;
            }

            var unlockedIds = saveService.Data.unlockedBallIds;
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

