using UnityEngine;

[CreateAssetMenu(
    fileName = "LifeTalismanEffect", menuName = "Game/Talismans/Effects/Life")]
public class LifeTalismanEffect : TalismanEffect
{
    [SerializeField] private int _additionalLife = 50;

    public override void Apply(TreeLife tree)
    {
        if (tree == null) return;

        tree.ModifyMaxLife(_additionalLife);
    }

    public override void Remove(TreeLife tree)
    {
        if (tree == null) return;

        tree.ModifyMaxLife(-_additionalLife);
    }

    public override void Apply(Entity entity)
    {
        if (entity == null) return;

        entity.ModifyMaxLife(_additionalLife);
    }

    public override void Remove(Entity entity)
    {
        if (entity == null) return;

        entity.ModifyMaxLife(-_additionalLife);
    }
}