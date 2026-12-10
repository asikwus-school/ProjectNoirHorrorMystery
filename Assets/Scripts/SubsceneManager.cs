using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Subscene Manager implements a way of building a mechanism of switching environment in a scene with game objects representing "subscenes".
/// These consists of a fullscreen background-image, children representing details in the subscene and a behavior-script for mechanisms in that specific subscene.
/// </summary>
public class SubsceneManager : MonoBehaviour
{
    /// <summary>
    /// List with references to the subscenes.
    /// </summary>
    [SerializeField] private List<GameObject> subscenes = new List<GameObject>();

    public void SwitchSubscene(string subsceneName)
    {
        subscenes.Find(subscene => subscene.name == subsceneName).SetActive(true);
        foreach (var subscene in subscenes.FindAll(subsceneElement => subsceneElement.name != subsceneName))
        {
            subscene.SetActive(false);
        }
    }
}