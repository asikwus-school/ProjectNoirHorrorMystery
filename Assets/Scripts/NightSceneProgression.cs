using UnityEngine;

/// <summary>
/// Will increase the currentGameCycle by one upon the scene-progression.
/// Attach this script to the SceneLoader.
/// It must be able to find a gameCycleManager assigned with the same-named tag in order to work correctly.
/// </summary>
public class NightSceneProgression : MonoBehaviour
{
    private GameCycleManager _gameCycleManager;
    [SerializeField] private string daySceneName;
    private SceneLoader sl;

    void Start()
    {
        sl = GetComponent<SceneLoader>();
        _gameCycleManager = GameObject.FindGameObjectWithTag("GameCycleManager")
            .GetComponent<GameCycleManager>();
        if (_gameCycleManager == null)
            Debug.LogError("The NightSceneProgression couldn't find and attach a GameCycleManager. Define the tag \"GameCycleManager\" and make sure a GameCycleManager is available.");
        if (daySceneName == "")
            Debug.LogWarning("There's no path to the day scene assigned to the night scene progression.");
    }

    public void NextScene()
    {
        _gameCycleManager.NextGameCycle();
        sl.LoadSceneByName(daySceneName);
    }
}
