using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Holds game wide variables that can be accessed in multiple scenes.
/// Note that the GameObject with this component attached will be treated as one, and will be destroyed by the singleton pattern.
/// </summary>
public class GameSystemManager : MonoBehaviour
{
    // Singleton property
    public static GameSystemManager Instance { get; private set; }

    // System variables
    [FormerlySerializedAs("dayNightCycle")]
    [Tooltip("Which day-night cycle the game will start in. The first day is omitted.")]
    [Range(1,10)]
    public uint currentDayNightCycle;

    [FormerlySerializedAs("lastCycle")]
    [Tooltip(
        "How many in-game day-night cycles there are. It also marks which one will be the last cycle where you have to accuse a monster.")]
    [Range(1,10)]
    public uint dayNightCycles;

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Current day-night cycle can't be larger than the amount of day-night cycles.
        currentDayNightCycle = Math.Clamp(currentDayNightCycle, 1, dayNightCycles);
    }
#endif

    public void Awake()
    {
        // Singleton pattern (since there should be only one of these GameObjects with this behavior around)
        if (Instance != null && Instance != this)
        {
            Debug.Log("Found another game system manager object! The other instance present in this scene will be destroyed.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Hold the object the component is attached to alive across scenes
        DontDestroyOnLoad(gameObject);
    }

    public void NextDayNightCycle()
    {
        // Current day-night cycle can't be larger than the amount of day-night cycles.
        if (currentDayNightCycle <= dayNightCycles)
            currentDayNightCycle++;
    }
}