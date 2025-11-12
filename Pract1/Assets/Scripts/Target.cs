using System;
using UnityEngine;
[RequireComponent (typeof (Rigidbody))]
public class Target : MonoBehaviour
{
    public event Action OnDestroyed;

    void OnTriggerEnter(Collider other)
    {
    
        if (other.tag == "shot")
        {
            OnDestroyed();
            Destroy(gameObject);
        }
    }
}
