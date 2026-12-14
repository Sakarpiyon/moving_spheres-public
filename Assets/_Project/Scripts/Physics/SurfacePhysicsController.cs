using UnityEngine;

namespace MovingShpheres.Physics
{
    public sealed class SurfacePhysicsController : MonoBehaviour
    {
        [SerializeField] private PhysicsMaterial physicsMaterial;

        private void Awake()
        {
            var colliderComponent = GetComponent<Collider>();
            if (colliderComponent != null && physicsMaterial != null)
            {
                colliderComponent.material = physicsMaterial;
            }
        }
    }
}
