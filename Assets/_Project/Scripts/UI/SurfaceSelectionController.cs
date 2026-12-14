using MovingShpheres.Surfaces;
using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class SurfaceSelectionController : MonoBehaviour
    {
        [SerializeField] private SurfaceManager surfaceManager;

        public void SelectSurface(SurfaceDefinition definition)
        {
            if (surfaceManager != null)
            {
                surfaceManager.Spawn(definition);
            }
        }
    }
}

