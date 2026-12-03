using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour, IDamageable, IObservable<HealthData>
{
    [SerializeField] private int maxLife;

    private int currentLife;
    protected bool isDead;

    private readonly List<IObserve<HealthData>> _observers = new();

    public int CurrentLife => currentLife;
    public int MaxLife => maxLife;
    public bool IsDead => isDead;

    private int baseMaxLife;


    protected virtual void Awake()
    {
        baseMaxLife = maxLife;
        ResetEntity();
    }

    public virtual void ResetEntity()
    {
        maxLife = baseMaxLife;
        isDead = false;
        currentLife = maxLife;
        NotifyObservers();
    }

    public virtual void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentLife -= damage;

        if (currentLife <= 0)
        {
            currentLife = 0;
            isDead = true;
        }

        Debug.Log($"{name} recibió {damage} de daño. Vida restante: {currentLife}/{maxLife}");

        if (isDead)
        {
            Death();
        }

        NotifyObservers();
    }
    public void RestoreHealth(int amount)
    {
        if (isDead || amount <= 0 || currentLife >= maxLife)
            return;

        currentLife += amount;

        if (currentLife > maxLife)
        {
            currentLife = maxLife;
        }

        Debug.Log(name + " recuperó " + amount + " de vida. Vida actual: " + currentLife + "/" + maxLife);

        NotifyObservers();
    }

    public void ModifyMaxLife(int amount)
    {
        if (amount == 0)
            return;

        maxLife += amount;

        if (maxLife < 1)
            maxLife = 1;

        if (amount > 0)
            currentLife += amount;

        if (currentLife > maxLife)
            currentLife = maxLife;

        NotifyObservers();
    }

    protected void SetBaseMaxLife(int value)
    {
        baseMaxLife = Mathf.Max(1, value);
        maxLife = baseMaxLife;
    }

    public void AddObserver(IObserve<HealthData> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
            NotifyObserver(observer);
        }
    }

    public void RemoveObserver(IObserve<HealthData> observer)
    {
        if (observer != null)
            _observers.Remove(observer);
    }

    private void NotifyObservers()
    {
        HealthData healthData = new HealthData(currentLife, maxLife);

        foreach (IObserve<HealthData> observer in _observers.ToArray())
        {
            observer.OnNotify(healthData);
        }
    }

    private void NotifyObserver(IObserve<HealthData> observer)
    {
        HealthData healthData = new HealthData(currentLife, maxLife);
        observer.OnNotify(healthData);
    }

    public abstract void Death();
}