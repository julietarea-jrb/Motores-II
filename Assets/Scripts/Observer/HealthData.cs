

public struct HealthData 
{
    public int CurrentLife;
    public int MaxLife;

    public bool IsDead => CurrentLife <= 0;

    public HealthData(int currentLife, int maxLife)
    {
        CurrentLife = currentLife;
        MaxLife = maxLife;
    }
}
