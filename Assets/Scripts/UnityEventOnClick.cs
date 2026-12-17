using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class UnityEventOnClick : MonoBehaviour
{
    private Collider2D _collider2D;
    public UnityEvent onClick;

    private void Start()
    {
        _collider2D = GetComponent<Collider2D>();
        _collider2D.isTrigger = true;
    }

    private void OnMouseDown()
    {
        onClick?.Invoke();
    }
}
