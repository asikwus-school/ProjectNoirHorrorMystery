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
    private List<GameObject> subscenes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        subscenes = new List<GameObject>();
        for (int i = 0; i < transform.childCount; i++)
        {
            subscenes.Add(transform.GetChild(i).gameObject);
        }
    }

    public void SwitchSubscene(string subsceneName)
    {
        subscenes.Find(subscene => subscene.name != subsceneName).SetActive(false);
        subscenes.Find(subscene => subscene.name == subsceneName).SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
