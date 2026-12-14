using UnityEngine.SceneManagement;

namespace MovingShpheres.Core
{
    public static class SceneLoader
    {
        public static void Load(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}

