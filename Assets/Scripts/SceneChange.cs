using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    /// <summary>
    /// Method to change scene.
    /// </summary>
    /// <param name="sceneName">Name of the scene to change to. Make sure it's included in the build settings!</param>
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
