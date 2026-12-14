using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Tracks the day-night cycles of the game.
/// Note that the GameObject with this component attached will be treated as one,
/// and will be destroyed by the singleton pattern if there already is a GameObject with this component in the scene.
/// </summary>
public class DayNightCycleManager : MonoBehaviour
{
    /// <summary>
    /// Singleton property
    /// </summary>
    public static DayNightCycleManager Instance { get; private set; }

    /// <summary>
    /// How many day-night cycles the game will have.
    /// </summary>
    private const uint dayNightCycles = 2;

    // System variables

    [FormerlySerializedAs("dayNightCycle")]
    [Tooltip("Which day-night cycle the game will start in. The first day is omitted.")]
    [Range(1, dayNightCycles)]
    public uint currentDayNightCycle;

    public void Awake()
    {
        // Singleton pattern (since there should be only one of these GameObjects with this behavior around)
        if (Instance != null && Instance != this)
        {
            Debug.Log(
                "Found another game system manager object! The other instance present in this scene will be destroyed.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Hold the object the component is attached to alive across scenes
        DontDestroyOnLoad(gameObject);
    }

    public void NextDayNightCycle()
    {
        currentDayNightCycle++;
        // Current day-night cycle can't be larger than the amount of day-night cycles.
        if (currentDayNightCycle > dayNightCycles)
        {
            currentDayNightCycle = dayNightCycles;
        }
    }

    public void ResetDayNightCycle()
    {
        currentDayNightCycle = 1;
    }
}