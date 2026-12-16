using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationPopupUI : MonoBehaviour
{
    public static ConfirmationPopupUI Instance { get; private set; }

    [Header("Referencias de UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private TextMeshProUGUI confirmButtonText;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TextMeshProUGUI cancelButtonText;

    private Action _onConfirm;
    private Action _onCancel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (confirmButton != null)
            confirmButton.onClick.AddListener(HandleConfirm);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(HandleCancel);

        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void ShowConfirmation(
        string title,
        string message,
        Action onConfirm,
        Action onCancel = null,
        string confirmLabel = "Confirmar",
        string cancelLabel = "Cancelar")
    {
        _onConfirm = onConfirm;
        _onCancel = onCancel;

        if (titleText != null) titleText.text = title;
        if (messageText != null) messageText.text = message;
        if (confirmButtonText != null) confirmButtonText.text = confirmLabel;
        if (cancelButtonText != null) cancelButtonText.text = cancelLabel;

        if (cancelButton != null)
            cancelButton.gameObject.SetActive(true);

        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    public void ShowRewardNotice(
        string title,
        string message,
        Action onClaim,
        string claimLabel = "Reclamar")
    {
        _onConfirm = onClaim;
        _onCancel = null;

        if (titleText != null) titleText.text = title;
        if (messageText != null) messageText.text = message;
        if (confirmButtonText != null) confirmButtonText.text = claimLabel;

        if (cancelButton != null)
            cancelButton.gameObject.SetActive(false);

        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    private void HandleConfirm()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        Action callback = _onConfirm;
        _onConfirm = null;
        _onCancel = null;
        callback?.Invoke();
    }

    private void HandleCancel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        Action callback = _onCancel;
        _onConfirm = null;
        _onCancel = null;
        callback?.Invoke();
    }
}