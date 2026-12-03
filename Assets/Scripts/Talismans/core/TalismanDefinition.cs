using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTalisman", menuName = "Game/Talismans/Talisman Definition")]
public class TalismanDefinition : ScriptableObject
{
    [Header("Identification")]
    [SerializeField] private string _talismanName;
    [SerializeField] private string _description;

    [Header("Visual")]
    [SerializeField] private GameObject _visualPrefab;

    [Header("Effects")]
    [SerializeField] private List<TalismanEffect> _effects = new();

    public string TalismanName => _talismanName;
    public string Description => _description;
    public GameObject VisualPrefab => _visualPrefab;
    public IReadOnlyList<TalismanEffect> Effects => _effects;
}