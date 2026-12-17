using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Yarn.Unity;

[RequireComponent(typeof(ListOfConditions))]
public class InterrogationManager : MonoBehaviour
{
    private ListOfConditions loc;

    private void Start()
    {
        loc = GetComponent<ListOfConditions>();
    }

    [YarnCommand("mark_interrogation_done")]
    public void MarkInterrogationDone(string interrogationName)
    {
        loc.AchieveCondition(interrogationName);
    }
}