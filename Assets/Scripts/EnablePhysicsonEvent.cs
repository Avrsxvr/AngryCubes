using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnablePhysicsonEvent : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        UIButtonHandler.OnUIStartButtonClicked += StartPhysicsOnButtonClicked;
        rb.isKinematic = true; // Initially set to kinematic to disable physics
    }

    private void StartPhysicsOnButtonClicked()
    {
        rb.isKinematic = false; // Enable physics by setting isKinematic to false
        rb.useGravity = true; // Ensure gravity is enabled

    }
    
    private void OnDestroy()
    {
        UIButtonHandler.OnUIStartButtonClicked -= StartPhysicsOnButtonClicked; // Unsubscribe to avoid memory leaks
    }
   
}
