using System;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonHandler : MonoBehaviour
{
    [SerializeField] private Button UIStartButton;
    [SerializeField] private Button UIShootButton;
    [SerializeField] private Button UIResetButton;
    [SerializeField] private Button UIRestartButton;

    public static event Action OnUIStartButtonClicked;
    public static event Action OnUIShootButtonClicked;
    public static event Action OnUIResetButtonClicked;
    public static event Action OnUIRestartButtonClicked;

    void Start()
    {
        UIStartButton.onClick.AddListener(OnStartbuttonClicked);
        UIShootButton.onClick.AddListener(OnShootbuttonClicked);
        UIResetButton.onClick.AddListener(OnResetbuttonClicked);
        UIRestartButton.onClick.AddListener(OnRestartButtonClicked);

        UIShootButton.gameObject.SetActive(false);
    }

    void OnStartbuttonClicked()
    {
        OnUIStartButtonClicked?.Invoke();
        UIStartButton.gameObject.SetActive(false);
        UIShootButton.gameObject.SetActive(true);
    }

    void OnShootbuttonClicked()
    {
        OnUIShootButtonClicked?.Invoke();
    }

    void OnResetbuttonClicked()
    {
        OnUIResetButtonClicked?.Invoke();
        UIStartButton.gameObject.SetActive(true);
        UIShootButton.gameObject.SetActive(false);
    }

    void OnRestartButtonClicked()
    {
        OnUIRestartButtonClicked?.Invoke();
        UIStartButton.gameObject.SetActive(true);
        UIShootButton.gameObject.SetActive(false);
    }
}
