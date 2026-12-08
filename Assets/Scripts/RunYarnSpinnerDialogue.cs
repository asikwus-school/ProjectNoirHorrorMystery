using UnityEngine;
using UnityEngine.Events;
using Yarn.Unity;
using Yarn.Unity.Attributes;

public class RunYarnSpinnerDialogue : MonoBehaviour
{
    public YarnProject project;
    [SerializeField] private DialogueRunner dialogueRunner;
    public UnityEvent onDialogueStart, onDialogueStop;

    [YarnNode(nameof(project))] public string node;

    public void StartDialogue()
    {
        _ = RunDialogue();
    }
    private async YarnTask RunDialogue()
    {
        onDialogueStart?.Invoke();
        await dialogueRunner.Stop();
        await dialogueRunner.RunDialogue(node);
        onDialogueStop?.Invoke();
    }
}
