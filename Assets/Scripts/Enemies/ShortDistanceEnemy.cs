using System.Collections.Generic;
using UnityEngine;

public class ShortDistanceEnemy : BehaviourTreeEnemy
{
    [Header("Talisman Theft")]
    [SerializeField] private float _treeDetectionRange = 25f;
    [SerializeField] private float _stealRange = 2f;
    [SerializeField] private float _movementSpeed = 6f;

    [Header("Escape")]
    [SerializeField] private float _escapeDistance = 35f;

    [Header("Tree Attack")]
    [SerializeField] private int _treeAttackDamage = 5;
    [SerializeField] private float _treeAttackInterval = 2f;
    [SerializeField] private float _treeAttackRange = 2.5f;

    private float _treeAttackTimer;

    private Transform _energyTree;
    private TalismanSystem _talismanSystem;

    private TalismanDefinition _targetTalisman;
    private TalismanDefinition _stolenTalisman;
    private bool _hasStolenTalisman;

    public void Init(
        PlayerTargetSelector targetSelector,
        TalismanSystem talismanSystem,
        Transform energyTree)
    {
        _targetSelector = targetSelector;
        _talismanSystem = talismanSystem;
        _energyTree = energyTree;
    }

    public override void OnCreated()
    {
        ClearTarget();

        _targetTalisman = null;
        _stolenTalisman = null;
        _hasStolenTalisman = false;
        _treeAttackTimer = 0f;

        base.OnCreated();
    }

    protected override INode BuildBehaviourTree()
    {
        return new SelectorNode(new List<INode>
        {
            new SequenceNode(new List<INode>
            {
                new QuestionNode(() => _hasStolenTalisman),
                new ActionNode(() => EscapeBehaviour())
            }),

            new SequenceNode(new List<INode>
            {
                new QuestionNode(() => IsTreeInDetectionRange()),
                new QuestionNode(() => HasTalismans()),
                new ActionNode(() => ApproachAndSteal())
            }),

            new SequenceNode(new List<INode>
            {
                new QuestionNode(() => IsTreeInDetectionRange()),
                new QuestionNode(() => !HasTalismans()),
                new ActionNode(() => AttackTreeBehaviour())
            }),

            new ActionNode(() => NodeState.Running)
        });
    }

    private bool HasTalismans()
    {
        if (_talismanSystem == null)
            return false;

        return _talismanSystem.GetTalismanToSteal() != null;
    }

    private NodeState AttackTreeBehaviour()
    {
        if (_energyTree == null)
            return NodeState.Failure;

        Vector3 direction = _energyTree.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > _treeAttackRange)
        {
            direction.Normalize();

            transform.position +=
                direction * _movementSpeed * Time.deltaTime;

            transform.rotation = Quaternion.LookRotation(direction);

            return NodeState.Running;
        }

        _treeAttackTimer -= Time.deltaTime;

        if (_treeAttackTimer <= 0f)
        {
            TreeLife tree = _energyTree.GetComponent<TreeLife>();

            if (tree == null)
                return NodeState.Failure;

            tree.ConsumeEnergy(_treeAttackDamage);

            _treeAttackTimer = _treeAttackInterval;
        }

        return NodeState.Running;
    }

    private bool IsTreeInDetectionRange()
    {
        if (_energyTree == null || _talismanSystem == null)
            return false;

        float distance = Vector3.Distance(
            transform.position,
            _energyTree.position
        );

        return distance <= _treeDetectionRange;
    }

    private NodeState ApproachAndSteal()
    {
        if (_energyTree == null || _talismanSystem == null)
            return NodeState.Failure;

        if (_targetTalisman == null)
        {
            _targetTalisman = _talismanSystem.GetTalismanToSteal();
        }

        if (_targetTalisman == null)
            return NodeState.Failure;

        Vector3 direction = _energyTree.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= _stealRange)
        {
            bool stolen = _talismanSystem.RemoveTalisman(_targetTalisman);

            if (stolen)
            {
                _hasStolenTalisman = true;
                _stolenTalisman = _targetTalisman;
                EventManager.Trigger(new TalismanStolenEvent(_stolenTalisman));
                return NodeState.Success;
            }

            return NodeState.Failure;
        }

        direction.Normalize();

        transform.position +=
            direction * _movementSpeed * Time.deltaTime;

        transform.rotation = Quaternion.LookRotation(direction);

        return NodeState.Running;
    }

    private NodeState EscapeBehaviour()
    {
        if (_energyTree == null)
            return NodeState.Failure;

        Vector3 direction = transform.position - _energyTree.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance >= _escapeDistance)
        {
            _stolenTalisman = null;
            _hasStolenTalisman = false;
            ReturnToPoolWithoutDeath();
            return NodeState.Success;
        }

        if (direction == Vector3.zero)
            direction = -transform.forward;

        direction.Normalize();

        transform.position +=
            direction * _movementSpeed * Time.deltaTime;

        transform.rotation = Quaternion.LookRotation(direction);

        return NodeState.Running;
    }

    public override void Death()
    {
        if (_hasStolenTalisman && _stolenTalisman != null && _talismanSystem != null)
        {
            _talismanSystem.EquipTalisman(_stolenTalisman);
            _stolenTalisman = null;
            _hasStolenTalisman = false;
        }

        ClearTarget();
        base.Death();
    }

    protected override void OnPlayerDeath()
    {
        base.OnPlayerDeath();
        ClearTarget();
    }
}