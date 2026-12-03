using System.Collections.Generic;
using UnityEngine;

public class PlayerTargetSelector : MonoBehaviour, IPlayersTarget
{
    [SerializeField] private List<Entity> _playerList;
    [SerializeField] private float _searchRadius;

    public List<Entity> GetPlayersInRange(Transform origin)
    {
        List<Entity> playersInRange = new List<Entity>();

        if (origin == null || _playerList == null)
            return playersInRange;

        foreach (Entity player in _playerList)
        {
            if (player == null ||
                player.IsDead ||
                !player.gameObject.activeInHierarchy)
                continue;

            float distance = Vector3.Distance(
                origin.position,
                player.transform.position
            );

            if (distance <= _searchRadius)
            {
                playersInRange.Add(player);
            }
        }

        return playersInRange;
    }
}