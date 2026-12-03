using UnityEngine;
using System.Collections;

public class LastCurseEffectsController : MonoBehaviour
{
    [Header("Last Curse Materials")]
    [SerializeField] private Material _nubosidadMaterial;
    [SerializeField] private Material _vignetteMaterial;

    private static readonly int ActivoID = Shader.PropertyToID("_activo");

    private Coroutine _resetCoroutine;

    public void Activate(float duration)
    {
        if (_resetCoroutine != null)
        {
            StopCoroutine(_resetCoroutine);
        }

        SetEffects(true);

        _resetCoroutine = StartCoroutine(DisableEffectsAfter(duration));
    }

    private IEnumerator DisableEffectsAfter(float duration)
    {
        yield return new WaitForSeconds(duration);

        SetEffects(false);

        _resetCoroutine = null;

        Debug.Log("PLUTO: EFECTOS DE LA ÚLTIMA MALDICIÓN DESACTIVADOS");
    }

    private void SetEffects(bool active)
    {
        int value = active ? 1 : 0;

        if (_nubosidadMaterial != null)
            _nubosidadMaterial.SetInt(ActivoID, value);

        if (_vignetteMaterial != null)
            _vignetteMaterial.SetInt(ActivoID, value);
    }

    private void OnDisable()
    {
        SetEffects(false);
    }
}