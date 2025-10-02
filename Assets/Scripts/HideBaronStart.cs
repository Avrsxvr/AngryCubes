using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideBaronStart : MonoBehaviour
{

    [SerializeField] private Canvas ARMagicBar;
    // Start is called before the first frame update
    void Start()
    {
        UIButtonHandler.OnUIStartButtonClicked += OnStartButtonClicked;
        UIButtonHandler.OnUIResetButtonClicked += OnResetButtonClicked;


    }

    private void OnStartButtonClicked()
    {
        ARMagicBar.enabled = false; // Hide the canvas when the start button is clicked
    }
    
    private void OnResetButtonClicked()
    {
        ARMagicBar.enabled = true; // Show the canvas when the reset button is clicked
    }

}
