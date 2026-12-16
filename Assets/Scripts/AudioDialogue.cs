using UnityEngine;
using Yarn.Unity;

public class AudioDialogue : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip wrongAnswer;
    public AudioClip rightAnswer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
[YarnCommand("SoundWrongAnswer")]
    private void WrongAnswer()
    {
        audioSource.PlayOneShot(wrongAnswer);
    }
    [YarnCommand("SoundRightAnswer")]
    private void RightAnswer()
    {
        audioSource.PlayOneShot(rightAnswer);
    }
}
