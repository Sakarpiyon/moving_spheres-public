using MovingShpheres.Balls;
using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class BallSelectionController : MonoBehaviour
    {
        [SerializeField] private BallManager ballManager;

        public void SelectBall(BallDefinition definition)
        {
            if (ballManager != null)
            {
                ballManager.Spawn(definition);
            }
        }
    }
}

