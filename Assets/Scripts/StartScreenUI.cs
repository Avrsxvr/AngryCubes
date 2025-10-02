using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StartScreenUI : MonoBehaviour
{
    [SerializeField] private RectTransform startScreenPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private float slideDuration = 0.5f;

    private Vector2 originalPosition;

    void Start()
    {
        // Store the initial position of the panel
        originalPosition = startScreenPanel.anchoredPosition;

        // Hook up play button
        playButton.onClick.AddListener(SlideUpStartScreen);
    }

    void SlideUpStartScreen()
    {
        StartCoroutine(SlidePanelUp());
    }

    IEnumerator SlidePanelUp()
    {
        Vector2 startPos = originalPosition;
        Vector2 endPos = startPos + new Vector2(0, startScreenPanel.rect.height);

        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            startScreenPanel.anchoredPosition = Vector2.Lerp(startPos, endPos, elapsed / slideDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        startScreenPanel.anchoredPosition = endPos;
        startScreenPanel.gameObject.SetActive(false); // Optional: disable after animation
    }
}
// This script handles the start screen UI, allowing it to slide up when the play button is clicked.   
// It uses a coroutine to animate the sliding effect over a specified duration.