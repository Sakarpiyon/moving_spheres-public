using MovingShpheres.Core;
using MovingShpheres.Monetization;
using MovingShpheres.Physics;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Balls
{
    public sealed class BallManager : MonoBehaviour
    {
        [SerializeField] private BallDefinition currentBall;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private BallPhysicsController activeBall;

        public BallPhysicsController ActiveBall { get { return activeBall; } }

        public bool Spawn(BallDefinition definition)
        {
            if (definition == null || definition.prefab == null)
            {
                return false;
            }

            var saveService = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<ISaveService>() : null;
            var entitlementService = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<IEntitlementService>() : null;
            if (!definition.IsUnlocked(saveService, entitlementService))
            {
                return false;
            }

            if (activeBall != null)
            {
                Destroy(activeBall.gameObject);
            }

            currentBall = definition;
            var position = spawnPoint != null ? spawnPoint.position : transform.position;
            var rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            var instance = Instantiate(definition.prefab, position, rotation);
            activeBall = instance.GetComponent<BallPhysicsController>();

            if (activeBall != null)
            {
                activeBall.ApplyProfile(definition.physicsProfile);
            }

            return true;
        }
    }
}

