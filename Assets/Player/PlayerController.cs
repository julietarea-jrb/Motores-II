
using UnityEngine;

public class PlayerController : Entity, IShoot
{
    [SerializeField] private PlayerInputs _inputs;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private BulletFactoryPooled _bulletFactory;
    [SerializeField] private Transform muzzle;
    [SerializeField] private HealthBarUI _healthBar;

    [Header("Auto Aim")]
    [SerializeField] private PlayerAutoAim _playerAutoAim;

    [Header("Shooting Settings")]
    [SerializeField] private float _fireRate = 0.2f;

    private float _nextFireTime = 0f;
    private bool _shootDeactivated;

    [Header("Barrier Settings")]
    [SerializeField] private BarrierFactoryPooled _barrierFactory;
    [SerializeField] private int _maxActiveBarriers = 3;

    private int _activeBarriers;
    private bool _wasBarrierPressed;

    [SerializeField] private Transform _barrierSpawnPoint;

    protected override void Awake()
    {
        base.Awake();

        if (_playerAutoAim == null)
            _playerAutoAim = GetComponent<PlayerAutoAim>();

        if (_playerAutoAim != null)
            _playerAutoAim.Initialize(muzzle);
    }

    private void Update()
    {
        if (IsDead) return;

        Vector3 direction = _inputs.MovementInput;
        _playerMovement.Move(direction);

        if (_playerAutoAim != null)
            _playerAutoAim.RefreshAim();

        bool barrierPressed = _inputs.IsBarrierTriggered;

        if (barrierPressed && !_wasBarrierPressed)
            PlaceBarrier();

        _wasBarrierPressed = barrierPressed;

        if (_inputs.isShootTriggered && Time.time >= _nextFireTime)
        {
            ActivateShoot();
            _nextFireTime = Time.time + _fireRate;
        }
    }

    public void ActivateShoot()
    {
        if (_shootDeactivated || IsDead) return;

        if (_playerAutoAim != null)
            _playerAutoAim.RefreshAim();

        var bullet = _bulletFactory.CreateTyped(
            muzzle.position,
            muzzle.rotation
        );

        if (bullet == null) return;

        Vector3 shootDirection = _playerAutoAim != null
            ? _playerAutoAim.AimDirection
            : muzzle.forward;

        bullet.SetDirection(shootDirection);

        // Notificar al AudioManager que el jugador disparó.
        EventManager.Trigger(new PlayerShotEvent());

        Debug.Log("Player disparó hacia: " + shootDirection);
    }

    public void DeActivateShoot()
    {
        if (_shootDeactivated)
            return;

        _shootDeactivated = true;

        Debug.Log("player se quedó sin balas :(");
    }

    public override void Death()
    {
        Debug.LogError("PLAYER MURIÓ - ENVIANDO EVENTO");

        EventManager.Trigger(new PlayerDiedEvent());
    }

    private void OnEnable()
    {
        _inputs.EnableActions();

        if (_healthBar != null)
            AddObserver(_healthBar);
        else
            Debug.LogError("PlayerController: falta asignar HealthBarUI");
    }

    private void OnDisable()
    {
        RemoveObserver(_healthBar);
    }

    private void PlaceBarrier()
    {
        if (_barrierSpawnPoint == null || _barrierFactory == null)
            return;

        if (_activeBarriers >= _maxActiveBarriers)
            return;

        Barrier barrier = _barrierFactory.CreateTyped(
            _barrierSpawnPoint.position,
            _barrierSpawnPoint.rotation
        );

        if (barrier == null)
            return;

        _activeBarriers++;

        barrier.SetOnReturned(() =>
        {
            _activeBarriers = Mathf.Max(0, _activeBarriers - 1);
        });
    }

    public override void TakeDamage(int damage)
    {
        Debug.Log($"PLAYER: TakeDamage ejecutado. Daño recibido: {damage}");

        base.TakeDamage(damage);

        Debug.Log($"PLAYER: Vida actual después del daño: {CurrentLife}/{MaxLife}");
    }
}
