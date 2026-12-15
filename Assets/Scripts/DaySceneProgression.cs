using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Decides if the scene-progression will lead to night or accusation, based on if the currentGameCycle is on the last cycle or not.
/// Attach this script to the SceneLoader.
/// It must be able to find a gameCycleManager assigned with the same-named tag in order to work correctly.
/// </summary>
public class DaySceneProgression : MonoBehaviour
{
    private GameCycleManager _gameCycleManager;
    [FormerlySerializedAs("nightScene")] [SerializeField] private string nightSceneName;
    [FormerlySerializedAs("accuseScene")] [SerializeField] private string accuseSceneName;
    private SceneLoader sl;

    void Start()
    {
        sl = GetComponent<SceneLoader>();
        _gameCycleManager = GameObject.FindGameObjectWithTag("GameCycleManager")
            .GetComponent<GameCycleManager>();
        if (_gameCycleManager == null)
            Debug.LogError("The DaySceneProgression couldn't find and attach a gameCycleManager. Define the tag \"GameCycleManager\" and make sure a GameCycleManager is available in the scene.");
        if (nightSceneName == "")
            Debug.LogWarning("There's no path to the night scene assigned to the DaySceneProgression.");
        if (accuseSceneName == "")
            Debug.LogWarning("There's no path to the accuse scene assigned to the DaySceneProgression.");
    }

    public void NextScene()
    {
        sl.LoadSceneByName(_gameCycleManager.CurrentGameCycle == GameCycleManager.GameCycles
            ? accuseSceneName
            : nightSceneName);
    }
}