public struct EnemyKilledEvent
{
    public EnemyBase Enemy { get; }

    public EnemyKilledEvent(EnemyBase enemy)
    {
        Enemy = enemy;
    }
}