using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Room Selector implements a way of building a mechanism of switching environment in a scene with game objects representing "subscenes".
/// These consists of a fullscreen background-image, children representing details in the subscene and a behavior-script for mechanisms in that specific subscene.
/// Make sure the immediate children to the game object this script is placed on are the subscenes, otherwise undefined behavior may happen.
/// </summary>
public class RoomSelector : MonoBehaviour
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

    // Update is called once per frame
    void Update()
    {
    }
}