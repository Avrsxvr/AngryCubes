using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ResetRbPositionofObject : MonoBehaviour

{

    [SerializeField] private Rigidbody rb;

    private Vector3 rbStartPosition;
    private Quaternion rbStartRotation;
    // Start is called before the first frame update
    void Start()
    {
        UIButtonHandler.OnUIResetButtonClicked += ResetRbPositionOnButtonClicked;
        rbStartPosition = rb.transform.localPosition;
        rbStartRotation = rb.transform.localRotation;

    }


    private void ResetRbPositionOnButtonClicked()
    {
        rb.isKinematic = true; // Disable physics temporarily
        rb.transform.localPosition = rbStartPosition; // Reset position
        rb.transform.localRotation = rbStartRotation; // Reset rotation

        rb.velocity = Vector3.zero; // Reset velocity
        rb.angularVelocity = Vector3.zero; // Reset angular velocity

    }
    
    private void OnDestroy()
    {
        UIButtonHandler.OnUIResetButtonClicked -= ResetRbPositionOnButtonClicked; // Unsubscribe to avoid memory leaks
    }

    
}
