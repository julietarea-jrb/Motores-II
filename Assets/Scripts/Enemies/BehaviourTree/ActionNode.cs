using System;
using UnityEngine;

public class ActionNode : INode
{
    private readonly Func<NodeState> _action;

    public ActionNode(Func<NodeState> action)
    {
        _action = action;
    }

    public NodeState Evaluate()
    {
        return _action();
    }
}
