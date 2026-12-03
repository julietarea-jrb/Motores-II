using System.Collections.Generic;
using UnityEngine;

public abstract class TargetPlayer : EnemyBase
{
    [SerializeField]
    protected PlayerTargetSelector _targetSelector;

    private Entity _currentTarget;

    protected override Entity _target => _currentTarget;

    

    protected void RefreshTarget()
    {
        if (_playerIsDead)
        {
            ClearTarget();
            return;
        }

        if (_targetSelector == null)
            return;

        List<Entity> players =
            _targetSelector.GetPlayersInRange(transform);

        if (players.Count > 0)
        {
            Entity newTarget = players[0];

            if (_currentTarget != newTarget)
            {
                ChangeTarget(newTarget);
            }
        }
        else
        {
            ClearTarget();
        }
    }

    private void ChangeTarget(Entity newTarget)
    {
        _currentTarget = newTarget;
    }

    protected void ClearTarget()
    {
        _currentTarget = null;
    }

    protected List<Entity> GetPlayersInRange()
    {
        if (_targetSelector == null)
            return new List<Entity>();

        return _targetSelector.GetPlayersInRange(transform);
    }

    protected override void OnPlayerDeath()
    {
        base.OnPlayerDeath();
        ClearTarget();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        ClearTarget();
    }
}