using MovingShpheres.Core;
using MovingShpheres.Monetization;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Surfaces
{
    public sealed class SurfaceManager : MonoBehaviour
    {
        [SerializeField] private Transform surfaceRoot;
        [SerializeField] private GameObject activeSurface;

        public bool Spawn(SurfaceDefinition definition)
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

            if (activeSurface != null)
            {
                Destroy(activeSurface);
            }

            var parent = surfaceRoot != null ? surfaceRoot : transform;
            activeSurface = Instantiate(definition.prefab, parent.position, parent.rotation, parent);
            return true;
        }
    }
}

