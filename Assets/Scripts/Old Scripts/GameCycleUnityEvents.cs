using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// This invokes UnityEvents based on the currentGameCycle in a GameCycleManager.
/// Needs a GameCycleManager present in the scene in order to work.
/// </summary>
public class GameCycleUnityEvents : MonoBehaviour
{
    public UnityEvent[] gameCycleEvent;
    private GameCycleManager gcm;

    private void Start()
    {
        gcm = GameObject.FindGameObjectWithTag("GameCycleManager").GetComponent<GameCycleManager>();
        if (gcm == null)
        {
            Debug.LogError("Couldn't find a GameCycleManager in the scene. Please make sure one is available.");
            return;
        }

        gameCycleEvent[gcm.CurrentGameCycle-1]?.Invoke();
    }
}
