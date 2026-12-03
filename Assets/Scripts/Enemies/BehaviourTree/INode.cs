using UnityEngine;

public enum NodeState
{
    Running,
    Success,
    Failure
}

public interface INode
{
    NodeState Evaluate();
}
