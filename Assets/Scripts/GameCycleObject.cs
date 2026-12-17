using System;
using UnityEngine;

public class GameCycleObject : MonoBehaviour
{
    private GameCycleManager gcm;
    [Range(1,GameCycleManager.GameCycles)]
    [SerializeField] private uint activeOnGameCycle;

    private void Start()
    {
        gcm = GameObject.FindGameObjectWithTag("GameCycleManager").GetComponent<GameCycleManager>();
        if (gcm == null)
        {
            Debug.LogError("Couldn't find a GameCycleManager in the scene. Please make sure one is available.");
            return;
        }
        if (activeOnGameCycle != gcm.CurrentGameCycle)
            gameObject.SetActive(false);
    }
}
