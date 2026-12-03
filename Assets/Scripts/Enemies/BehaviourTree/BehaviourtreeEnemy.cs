using UnityEngine;

public abstract class BehaviourTreeEnemy : TargetPlayer
{
    protected INode _behaviourTree;

    private bool _isBehaviourSuspended;

    protected abstract INode BuildBehaviourTree();

    public bool IsBehaviourSuspended => _isBehaviourSuspended;

    public override void OnCreated()
    {
        base.OnCreated();

        _isBehaviourSuspended = false;
        _behaviourTree = BuildBehaviourTree();
    }

    protected virtual void Update()
    {
        if (_behaviourTree == null || _isBehaviourSuspended)
            return;

        RefreshTarget();

        _behaviourTree.Evaluate();
    }

    public void SuspendBehaviour()
    {
        _isBehaviourSuspended = true;
    }

    public void ResumeBehaviour()
    {
        _isBehaviourSuspended = false;
    }

    protected bool HasTarget()
    {
        return _target != null;
    }
}