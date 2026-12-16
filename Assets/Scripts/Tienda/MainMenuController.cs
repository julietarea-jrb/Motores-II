using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private bool _quitConfirmed = false;

    private void OnEnable()
    {
        Application.wantsToQuit += OnWantsToQuit;
    }

    private void OnDisable()
    {
        Application.wantsToQuit -= OnWantsToQuit;
    }

    public void SolicitarBorrarDatos()
    {
        if (ConfirmationPopupUI.Instance == null)
        {
            EjecutarBorradoDeDatos();
            return;
        }

        ConfirmationPopupUI.Instance.ShowConfirmation(
            "Borrar Datos de Juego",
            "¿Estás seguro? Se eliminarán todas tus monedas, mejoras y niveles desbloqueados. Esta acción no se puede deshacer.",
            onConfirm: EjecutarBorradoDeDatos,
            confirmLabel: "Borrar todo",
            cancelLabel: "Cancelar"
        );
    }

    private void EjecutarBorradoDeDatos()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        if (GameProgressManager.Instance != null)
        {
            Destroy(GameProgressManager.Instance.gameObject);
        }

        int currentScene = SceneManager.GetActiveScene().buildIndex;
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(currentScene);
        else
            SceneManager.LoadScene(currentScene);
    }

    public void SolicitarCompraTienda(string itemName, int price, Action onPurchaseSuccess)
    {
        if (ConfirmationPopupUI.Instance == null)
        {
            onPurchaseSuccess?.Invoke();
            return;
        }

        ConfirmationPopupUI.Instance.ShowConfirmation(
            "Confirmar Compra",
            $"¿Deseas comprar {itemName} por {price} monedas?",
            onConfirm: () => onPurchaseSuccess?.Invoke(),
            confirmLabel: "Comprar",
            cancelLabel: "Cancelar"
        );
    }

    public void SolicitarCerrarJuego()
    {
        if (ConfirmationPopupUI.Instance == null)
        {
            ConfirmarCierre();
            return;
        }

        ConfirmationPopupUI.Instance.ShowConfirmation(
            "Salir del Juego",
            "¿Seguro que deseas cerrar el juego?",
            onConfirm: ConfirmarCierre,
            confirmLabel: "Salir",
            cancelLabel: "Quedarse"
        );
    }

    private void ConfirmarCierre()
    {
        _quitConfirmed = true;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private bool OnWantsToQuit()
    {
        if (_quitConfirmed)
            return true;

        SolicitarCerrarJuego();
        return false;
    }
}