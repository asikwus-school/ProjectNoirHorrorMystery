using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Tracks the cycles of the core game.
/// Note that the GameObject with this component attached will be treated as one,
/// and will be destroyed by the singleton pattern if there already is a GameObject with this component in the scene.
/// Requires the tag "DayNightCycleManager" to be declared in order to be identified by scripts that access it.
/// </summary>
public class GameCycleManager : MonoBehaviour
{
    /// <summary>
    /// Singleton property
    /// </summary>
    public static GameCycleManager Instance { get; private set; }

    /// <summary>
    /// How many day-night cycles the game will have.
    /// </summary>
    public const uint GameCycles = 3;

    // System variables

    [FormerlySerializedAs("currentDayNightCycle")]
    [FormerlySerializedAs("dayNightCycle")]
    [Tooltip("Which cycle the game will start in.")]
    [Range(1, GameCycles)]
    [SerializeField]
    private uint currentGameCycle;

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
        tag = "GameCycleManager";

        // Hold the object the component is attached to alive across scenes
        DontDestroyOnLoad(gameObject);
    }

    public void NextGameCycle()
    {
        currentGameCycle++;
        // Current game cycle can't be larger than the amount of game cycles.
        if (currentGameCycle > GameCycles)
        {
            currentGameCycle = GameCycles;
        }
    }

    public void ResetGameCycle()
    {
        currentGameCycle = 1;
    }

    public uint CurrentGameCycle => currentGameCycle;
}