using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ListOfConditions : MonoBehaviour
{
    [SerializeField] private List<ConditionListItem> conditions;
    public UnityEvent onAllDone;

#if UNITY_EDITOR
    private void OnValidate()
    {
        CheckAchievedConditions();
    }
#endif

    public void AchieveCondition(string conditionName)
    {
        foreach (var conditionListItem in conditions)
        {
            if (conditionListItem.name == conditionName)
                conditionListItem.achieved = true;
        }
        CheckAchievedConditions();
    }

    private void CheckAchievedConditions()
    {
        if (conditions.TrueForAll(achieved => achieved.achieved))
            onAllDone?.Invoke();
    }
}

[Serializable]
public class ConditionListItem
{
    public string name;
    public bool achieved;
}