using System.Collections.Generic;
using UnityEngine;

public class TalismanSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TreeLife _tree;
    [SerializeField] private Transform _talismanAnchor;

    [Header("Starting Talismans")]
    [SerializeField] private List<TalismanDefinition> _startingTalismans = new();

    private readonly List<TalismanDefinition> _equippedTalismans = new();
    private readonly Dictionary<TalismanDefinition, GameObject> _talismanVisuals = new();

    private readonly Dictionary<Entity, List<TalismanDefinition>> _entityTalismans = new();

    private readonly Dictionary<Entity, Dictionary<TalismanDefinition, GameObject>>
        _entityVisuals = new();

    private void Start()
    {
        foreach (TalismanDefinition talisman in _startingTalismans)
        {
            EquipTalisman(talisman);
        }
    }


    public bool EquipTalisman(TalismanDefinition talisman)
    {
        if (talisman == null || _tree == null)
            return false;

        if (_equippedTalismans.Contains(talisman))
            return false;

        foreach (TalismanEffect effect in talisman.Effects)
        {
            if (effect != null)
                effect.Apply(_tree);
        }

        if (talisman.VisualPrefab != null && _talismanAnchor != null)
        {
            GameObject visual = Instantiate(talisman.VisualPrefab, _talismanAnchor);

            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            _talismanVisuals.Add(talisman, visual);
        }

        _equippedTalismans.Add(talisman);

        Debug.Log("Talismán equipado en el árbol: " + talisman.TalismanName);

        return true;
    }

    public bool RemoveTalisman(TalismanDefinition talisman)
    {
        if (talisman == null || _tree == null)
            return false;

        if (!_equippedTalismans.Contains(talisman))
            return false;

        foreach (TalismanEffect effect in talisman.Effects)
        {
            if (effect != null)
                effect.Remove(_tree);
        }

        if (_talismanVisuals.TryGetValue(talisman, out GameObject visual))
        {
            Destroy(visual);
            _talismanVisuals.Remove(talisman);
        }

        _equippedTalismans.Remove(talisman);

        Debug.Log("Talismán retirado del árbol: " + talisman.TalismanName);

        return true;
    }


    public bool EquipTalisman(
        TalismanDefinition talisman,
        Entity recipient,
        Transform visualAnchor)
    {
        if (talisman == null || recipient == null || recipient.IsDead)
            return false;

        if (!_entityTalismans.ContainsKey(recipient))
            _entityTalismans.Add(recipient, new List<TalismanDefinition>());

        List<TalismanDefinition> equipped = _entityTalismans[recipient];

        if (equipped.Contains(talisman))
            return false;

        foreach (TalismanEffect effect in talisman.Effects)
        {
            if (effect != null)
                effect.Apply(recipient);
        }

        if (talisman.VisualPrefab != null && visualAnchor != null)
        {
            GameObject visual = Instantiate(talisman.VisualPrefab, visualAnchor);

            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            if (!_entityVisuals.ContainsKey(recipient))
            {
                _entityVisuals.Add(
                    recipient,
                    new Dictionary<TalismanDefinition, GameObject>()
                );
            }

            _entityVisuals[recipient].Add(talisman, visual);
        }

        equipped.Add(talisman);

        Debug.Log(
            "Talismán equipado en " + recipient.name + ": " + talisman.TalismanName
        );

        return true;
    }

    public bool RemoveTalismanFromEntity(
        TalismanDefinition talisman,
        Entity recipient)
    {
        if (talisman == null || recipient == null)
            return false;

        if (!_entityTalismans.TryGetValue(recipient, out List<TalismanDefinition> equipped))
            return false;

        if (!equipped.Contains(talisman))
            return false;

        foreach (TalismanEffect effect in talisman.Effects)
        {
            if (effect != null)
                effect.Remove(recipient);
        }

        if (_entityVisuals.TryGetValue(recipient, out var visuals))
        {
            if (visuals.TryGetValue(talisman, out GameObject visual))
            {
                Destroy(visual);
                visuals.Remove(talisman);
            }
        }

        equipped.Remove(talisman);

        Debug.Log(
            "Talismán retirado de " + recipient.name + ": " + talisman.TalismanName
        );

        return true;
    }


    public bool TransferTalismanToEntity(
        TalismanDefinition talisman,
        Entity recipient,
        Transform visualAnchor)
    {
        if (talisman == null || recipient == null || recipient.IsDead)
            return false;

        if (!_equippedTalismans.Contains(talisman))
            return false;

        if (_entityTalismans.TryGetValue(recipient, out List<TalismanDefinition> equipped))
        {
            if (equipped.Contains(talisman))
                return false;
        }

        if (!RemoveTalisman(talisman))
            return false;

        return EquipTalisman(talisman, recipient, visualAnchor);
    }


    public bool HasTalisman(TalismanDefinition talisman)
    {
        return talisman != null && _equippedTalismans.Contains(talisman);
    }

    public TalismanDefinition GetTalismanToSteal()
    {
        if (_equippedTalismans.Count == 0)
            return null;

        int randomIndex = Random.Range(0, _equippedTalismans.Count);

        return _equippedTalismans[randomIndex];
    }

    public bool HasTalisman(Entity recipient, TalismanDefinition talisman)
    {
        return recipient != null &&
               talisman != null &&
               _entityTalismans.TryGetValue(recipient, out List<TalismanDefinition> equipped) &&
               equipped.Contains(talisman);
    }

    public void RemoveAllTalismansFromEntity(Entity recipient)
    {
        if (recipient == null)
            return;

        if (!_entityTalismans.TryGetValue(
            recipient,
            out List<TalismanDefinition> equipped))
        {
            return;
        }

        List<TalismanDefinition> talismansToRemove = new(equipped);

        foreach (TalismanDefinition talisman in talismansToRemove)
        {
            RemoveTalismanFromEntity(talisman, recipient);
        }

        _entityTalismans.Remove(recipient);

        if (_entityVisuals.TryGetValue(recipient, out var visuals))
        {
            foreach (GameObject visual in visuals.Values)
            {
                if (visual != null)
                    Destroy(visual);
            }

            _entityVisuals.Remove(recipient);
        }

        Debug.Log("[TALISMAN SYSTEM] Se limpiaron todos los talismanes de " + recipient.name);
    }
}