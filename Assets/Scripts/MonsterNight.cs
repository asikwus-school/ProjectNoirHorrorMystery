using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MonsterNight : MonoBehaviour
{
    public SpriteMask flashlight;

    public void OnTriggerEnter(Collider other)
    {
       
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Monster"))
        {
            flashlight.enabled = false;
            Debug.Log("Working");
        }
    }
    
}
