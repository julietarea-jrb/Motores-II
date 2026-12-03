using System.Collections.Generic;

public class SelectorNode : INode
{
    private readonly List<INode> _children;

    public SelectorNode(List<INode> children)
    {
        _children = children;
    }

    public NodeState Evaluate()
    {
        foreach (INode child in _children)
        {
            NodeState state = child.Evaluate();

            if (state != NodeState.Failure)
                return state;
        }

        return NodeState.Failure;
    }
}
