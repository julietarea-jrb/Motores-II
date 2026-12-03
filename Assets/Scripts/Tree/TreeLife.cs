using UnityEngine;
using UnityEngine.Events;

public class TreeLife : Entity
{
    [Header("Health Bar")]
    [SerializeField] private HealthBarUI _healthBar;

    private bool _hasReportedDeath;

    protected override void Awake()
    {
        SetBaseMaxLife(150);

        base.Awake();
    }

    private void Start()
    {
        if (_healthBar != null)
            AddObserver(_healthBar);
    }

    public void ConsumeEnergy(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        TakeDamage(amount);
    }

    public override void Death()
    {
        if (_hasReportedDeath)
            return;

        _hasReportedDeath = true;

        Debug.Log("¡El árbol de energía murió!");

        EventManager.Trigger(new TreeDiedEvent());
    }

    public override void ResetEntity()
    {
        base.ResetEntity();
        _hasReportedDeath = false;
    }
}
