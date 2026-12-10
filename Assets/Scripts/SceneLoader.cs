using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SceneLoader : MonoBehaviour
{
    public Animator transition;

    public void LoadNextScene()
    {
        if (transition != null)
        {
            StartCoroutine(SceneTransitionByIndex(SceneManager.GetActiveScene().buildIndex + 1));
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        if (transition != null)
        {
            StartCoroutine(SceneTransitionByIndex(sceneIndex));
        }
        else
        {
            SceneManager.LoadScene(sceneIndex);
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        if (transition != null)
        {
            StartCoroutine(SceneTransitionByName(sceneName));
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    IEnumerator SceneTransitionByIndex(int sceneIndex)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transition.GetCurrentAnimatorStateInfo(0).length);

        SceneManager.LoadScene(sceneIndex);
    }

    IEnumerator SceneTransitionByName(string sceneName)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transition.GetCurrentAnimatorStateInfo(0).length);

        SceneManager.LoadScene(sceneName);
    }
}