using UnityEngine;

namespace MovingShpheres.Balls
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Ball Profile Database")]
    public sealed class BallProfileDatabase : ScriptableObject
    {
        [SerializeField] private BallDefinition[] balls;

        public BallDefinition[] Balls { get { return balls; } }

        public BallDefinition FindById(string id)
        {
            if (balls == null)
            {
                return null;
            }

            for (int i = 0; i < balls.Length; i++)
            {
                if (balls[i] != null && balls[i].id == id)
                {
                    return balls[i];
                }
            }

            return null;
        }
    }
}

