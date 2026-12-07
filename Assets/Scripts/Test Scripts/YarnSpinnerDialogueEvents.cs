using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Yarn.Unity;

public class YarnSpinnerDialogueEvents : DialoguePresenterBase
{
    public UnityEvent OnDialogueStart, OnDialogueCompletion;

    public override YarnTask OnDialogueStartedAsync(CancellationToken token)
    {
        OnDialogueStart?.Invoke();
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueCompleteAsync(CancellationToken token)
    {
        OnDialogueCompletion?.Invoke();
        return YarnTask.CompletedTask;
    }
}
