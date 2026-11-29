using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Yarn.Unity;

public class InterrogationDoneCheck : MonoBehaviour
{
    // [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private List<InterrogationCheck> interrogationChecks;
    public UnityEvent onAllDone;

    [YarnCommand("mark_interrogation_done")]
    public void MarkInterrogationDone(string interrogationName)
    {
        foreach (var interrogationCheck in interrogationChecks)
        {
            if (interrogationCheck.name == interrogationName)
                interrogationCheck.done = true;
        }
        if (interrogationChecks.TrueForAll(check => check.done))
            onAllDone?.Invoke();
    }
}

[Serializable]
public class InterrogationCheck
{
    public string name;
    public bool done;
}