using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ReturnToMenuDirectTrigger : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void OnPointerDown(PointerEventData eventData)
    {
        ConfirmationPopupUI popup = ConfirmationPopupUI.Instance;
        if (popup == null)
            popup = FindFirstObjectByType<ConfirmationPopupUI>(FindObjectsInactive.Include);

        if (popup != null)
        {
            popup.gameObject.SetActive(true);
            Canvas popupCanvas = popup.GetComponentInParent<Canvas>();
            if (popupCanvas != null)
                popupCanvas.sortingOrder = 200;

            popup.ShowConfirmation(
                "Volver al Menú Principal",
                "¿Seguro que quieres abandonar la partida actual? Perderás el progreso de este nivel.",
                onConfirm: () =>
                {
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(mainMenuSceneName);
                },
                onCancel: null,
                confirmLabel: "Salir al menú",
                cancelLabel: "Seguir jugando"
            );
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}