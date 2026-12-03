using System;

public class QuestionNode : INode
{
    private readonly Func<bool> _question;

    public QuestionNode(Func<bool> question)
    {
        _question = question;
    }

    public NodeState Evaluate()
    {
        return _question()
            ? NodeState.Success
            : NodeState.Failure;
    }
}