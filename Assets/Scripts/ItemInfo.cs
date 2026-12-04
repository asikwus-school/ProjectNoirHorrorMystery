using UnityEngine;

public unityEvent OnMouseOver;
public UnityEvent OnMouseExit;




public class ItemInfo : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnMouseOver()
    {
        // Display item information when the mouse is over the item
        Debug.Log("Item: " + gameObject.name);
    }
}

{
    void OnMouseExit()
    {
        // Hide item information when the mouse exits the item
        Debug.Log("Mouse exited item: " + gameObject.name);
    }
}