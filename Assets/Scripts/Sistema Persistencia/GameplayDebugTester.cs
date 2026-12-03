using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameplayDebugTester : MonoBehaviour
{
    [Header("Nivel a probar si entras directo a esta escena")]
    [SerializeField] private LevelData _fallbackLevel;

    private void Awake()
    {
        if (LevelSelection.SelectedLevel == null && _fallbackLevel != null)
        {
            LevelSelection.SelectedLevel = _fallbackLevel;
        }
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (GameProgressManager.Instance == null || Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            GameProgressManager.Instance.AddCoins(100);
            bool bought = GameProgressManager.Instance.TryBuyUpgrade("bullet_damage", 50);
            Debug.Log($"[TEST] Mejora Balas comprada: {bought} | Monedas: {GameProgressManager.Instance.Coins}");
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            GameProgressManager.Instance.AddCoins(100);
            bool bought = GameProgressManager.Instance.TryBuyUpgrade("tree_lizard", 80);
            Debug.Log($"[TEST] Lagartija comprada: {bought} | Reiniciando escena...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            GameProgressManager.Instance.DeleteAllData();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
#endif
}