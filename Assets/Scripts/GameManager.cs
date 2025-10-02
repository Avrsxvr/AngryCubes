using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Canvas ARMagicBar;

    private void OnEnable()
    {
        UIButtonHandler.OnUIRestartButtonClicked += RestartGame;
    }

    private void OnDisable()
    {
        UIButtonHandler.OnUIRestartButtonClicked -= RestartGame;
    }

    void RestartGame()
    {
        // Destroy all placed objects with a specific tag
        GameObject[] placedObjects = GameObject.FindGameObjectsWithTag("PlacedPrefab");
        foreach (GameObject obj in placedObjects)
        {
            Destroy(obj);
        }

        ARMagicBar.enabled = true;
    }

    // Make this public to assign in Inspector
    public void EnableARMagicBar()
    {
        ARMagicBar.enabled = true;
    }
}
