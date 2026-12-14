using UnityEngine;

namespace MovingShpheres.Surfaces
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Surface Profile Database")]
    public sealed class SurfaceProfileDatabase : ScriptableObject
    {
        [SerializeField] private SurfaceDefinition[] surfaces;

        public SurfaceDefinition[] Surfaces { get { return surfaces; } }

        public SurfaceDefinition FindById(string id)
        {
            if (surfaces == null)
            {
                return null;
            }

            for (int i = 0; i < surfaces.Length; i++)
            {
                if (surfaces[i] != null && surfaces[i].id == id)
                {
                    return surfaces[i];
                }
            }

            return null;
        }
    }
}

