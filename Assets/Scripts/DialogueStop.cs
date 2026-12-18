using UnityEngine;
using Yarn.Unity;

public class StopDialogueButton : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;

    public void StopDialogue()
    {
        if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
        {
            _ = dialogueRunner.Stop();
        }
    }
}
