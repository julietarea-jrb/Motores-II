using UnityEngine;

public abstract class TalismanEffect : ScriptableObject
{
    public abstract void Apply(TreeLife tree);
    public abstract void Remove(TreeLife tree);

    public virtual void Apply(Entity entity) { }
    public virtual void Remove(Entity entity) { }
}