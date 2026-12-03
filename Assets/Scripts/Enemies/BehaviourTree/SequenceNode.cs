using System.Collections.Generic;

public class SequenceNode : INode
{
    private readonly List<INode> _children;

    public SequenceNode(List<INode> children)
    {
        _children = children;
    }

    public NodeState Evaluate()
    {
        foreach (INode child in _children)
        {
            NodeState state = child.Evaluate();

            if (state != NodeState.Success)
                return state;
        }

        return NodeState.Success;
    }
}