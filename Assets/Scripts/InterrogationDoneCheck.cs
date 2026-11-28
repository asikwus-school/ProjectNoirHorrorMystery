using System;
using UnityEngine;
using UnityEngine.Events;
using Yarn.Unity;

public static class InterrogationDoneCheck
{
    // [SerializeField] private DialogueRunner dialogueRunner;
    private static bool monster1Done, monster2Done, monster3Done;
    // public UnityEvent onAllDone;

    [YarnCommand("mark")]
    public static void MarkInterrogationDone(string interrogationName)
    {
        switch (interrogationName)
        {
            case "monster 1": monster1Done = true; break;
            case "monster 2": monster2Done = true; break;
            case "monster 3": monster3Done = true; break;
            default: Debug.LogError($"Couldn't mark {interrogationName} done."); break;
        }
        // if (monster1Done&&monster2Done&&monster3Done)
            // onAllDone?.Invoke();
    }
}