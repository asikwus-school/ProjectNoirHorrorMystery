using System;
using UnityEngine;
using Yarn.Unity;

/// <summary>
/// Provides the currentGameCycle variable of a GameCycleManager to the Yarn Spinner Script API
/// Needs to be attached to a Yarn Spinner Dialog System, and requires a GameCycleManager in the scene in order to work.
/// </summary>
public class GameCycleDialogueInterface : MonoBehaviour
{
    private DialogueRunner dr;
    private GameCycleManager gcm;

    void Start()
    {
        dr = GetComponent<DialogueRunner>();
        if (dr == null)
        {
            Debug.LogError(
                "Couldn't find DialogRunner component. Make sure the script is attached to a Yarn Spinner Dialog System.");
            return;
        }

        gcm = GameObject.FindGameObjectWithTag("GameCycleManager").GetComponent<GameCycleManager>();
        if (gcm == null)
        {
            Debug.LogError("Couldn't find a GameCycleManager in the scene. Please make sure one is available.");
            return;
        }

        gcm.GameCycleChanged += GameCycleChange;
        GameCycleChange(gcm.CurrentGameCycle);
    }

    private void OnDestroy()
    {
        gcm.GameCycleChanged -= GameCycleChange;
    }

    void GameCycleChange(uint currentGameCycle)
    {
        dr.VariableStorage.SetValue("$currentGameCycle", currentGameCycle);
    }
}