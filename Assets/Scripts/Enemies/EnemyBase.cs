using System;
using UnityEngine;

public abstract class EnemyBase : Entity, IFactoryProduct
{
    [Header("Enemy Configuration")]
    [SerializeField] protected float _enemySpeed;
    [SerializeField] protected float _attackRange;

    protected abstract Entity _target { get; }

    protected bool _playerIsDead;

    private Action<IFactoryProduct> _returnToPool;
    private bool _hasReportedDeath;

    [Header("Posession")]
    private int _possessionDamageBonus;
    private int _possessionLifeBonus;

    private Renderer[] _possessionRenderers;
    private MaterialPropertyBlock _propertyBlock;
    private Color[] _originalColors;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorID =
        Shader.PropertyToID("_Color");

    [Header("UI")]
    [SerializeField] private HealthBarUI _healthBar;

    [Header("Animation")]
    [SerializeField] protected Animator _spriteAnimator;
    [SerializeField] private float _moveThreshold = 0.001f;

    private Vector3 _lastPosition;
    private bool _hasIsMovingParam;
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    protected virtual void OnEnable()
    {
        EventManager.Subscribe<PlayerDiedEvent>(
            OnPlayerDiedEvent
        );

        _hasReportedDeath = false;
    }

    protected virtual void OnDisable()
    {
        if (_healthBar != null)
            RemoveObserver(_healthBar);

        EventManager.Unsubscribe<PlayerDiedEvent>(
            OnPlayerDiedEvent
        );
    }

    protected virtual void LateUpdate()
    {
        if (!_hasIsMovingParam || _spriteAnimator == null)
            return;

        float sqrMoved = (transform.position - _lastPosition).sqrMagnitude;
        bool isMoving = sqrMoved > (_moveThreshold * _moveThreshold);

        _spriteAnimator.SetBool(IsMovingHash, isMoving);
        _lastPosition = transform.position;
    }

    public int GetModifiedDamage(int baseDamage)
    {
        return baseDamage + _possessionDamageBonus;
    }

    public void ApplyPossessionBonus(int lifeBonus, int damageBonus)
    {
        _possessionLifeBonus = lifeBonus;
        _possessionDamageBonus = damageBonus;

        ModifyMaxLife(_possessionLifeBonus);
    }

    public void RemovePossessionBonus()
    {
        if (_possessionLifeBonus > 0)
            ModifyMaxLife(-_possessionLifeBonus);

        _possessionLifeBonus = 0;
        _possessionDamageBonus = 0;
    }

    public void ClearPossessionDamageBonus()
    {
        _possessionDamageBonus = 0;
    }

    public bool HasTarget()
    {
        return _target != null;
    }

    public bool IsTargetInAttackRange()
    {
        if (_target == null)
            return false;

        float distance = Vector3.Distance(
            transform.position,
            _target.transform.position
        );

        return distance <= _attackRange;
    }

    protected void MoveTowardsTarget()
    {
        if (_target == null)
            return;

        Vector3 direction =
            (_target.transform.position - transform.position).normalized;

        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            transform.position +=
                direction * _enemySpeed * Time.deltaTime;

            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }

    public void Heal(int amount)
    {
        Debug.Log(name + " fue curado por " + amount + " puntos");
    }

    public virtual void OnCreated()
    {
        gameObject.SetActive(true);

        _playerIsDead = false;
        _hasReportedDeath = false;

        RemovePossessionBonus();
        if (_possessionRenderers != null)
            SetPossessionVisual(false);

        ResetEntity();

        if (LevelSelection.SelectedLevel != null && LevelSelection.SelectedLevel.EnemyHealthMultiplier > 1f)
        {
            int extraLife = Mathf.RoundToInt(MaxLife * (LevelSelection.SelectedLevel.EnemyHealthMultiplier - 1f));
            ModifyMaxLife(extraLife);
        }

        if (_healthBar == null)
            _healthBar = GetComponentInChildren<HealthBarUI>(true);

        if (_healthBar != null)
        {
            AddObserver(_healthBar);
            _healthBar.OnNotify(new HealthData(CurrentLife, MaxLife));
        }

        if (_spriteAnimator == null)
            _spriteAnimator = GetComponentInChildren<Animator>(true);

        _lastPosition = transform.position;
        _hasIsMovingParam = false;

        if (_spriteAnimator != null)
        {
            foreach (AnimatorControllerParameter param in _spriteAnimator.parameters)
            {
                if (param.nameHash == IsMovingHash && param.type == AnimatorControllerParameterType.Bool)
                {
                    _hasIsMovingParam = true;
                    _spriteAnimator.SetBool(IsMovingHash, false);
                    break;
                }
            }
        }

        GetComponent<EnemyTutorialTag>()?.NotifySpawn();
    }

    private void OnPlayerDiedEvent(PlayerDiedEvent evt)
    {
        OnPlayerDeath();
    }

    protected virtual void OnPlayerDeath()
    {
        _playerIsDead = true;
    }

    public void SetReturnToPool(
        Action<IFactoryProduct> returnAction)
    {
        _returnToPool = returnAction;
    }

    public override void Death()
    {
        GetComponent<EnemyTutorialTag>()?.NotifyDeath();
        ReportRemovalFromBattle();
        ReturnInstanceToPool();
    }

    protected void ReturnToPoolWithoutDeath()
    {
        ReportRemovalFromBattle();
        ReturnInstanceToPool();
    }

    private void ReportRemovalFromBattle()
    {
        if (!_hasReportedDeath)
        {
            _hasReportedDeath = true;
            EventManager.Trigger(new EnemyKilledEvent(this));
        }
    }

    private void ReturnInstanceToPool()
    {
        if (_returnToPool != null)
        {
            gameObject.SetActive(false);
            _returnToPool.Invoke(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void CachePossessionRenderers()
    {
        _possessionRenderers = GetComponentsInChildren<Renderer>(true);

        _originalColors = new Color[_possessionRenderers.Length];

        _propertyBlock = new MaterialPropertyBlock();

        for (int i = 0; i < _possessionRenderers.Length; i++)
        {
            Renderer renderer = _possessionRenderers[i];

            Material material = renderer.sharedMaterial;

            if (material != null && material.HasProperty(BaseColorID))
            {
                _originalColors[i] = material.GetColor(BaseColorID);
            }
            else if (material != null && material.HasProperty(ColorID))
            {
                _originalColors[i] = material.GetColor(ColorID);
            }
            else
            {
                _originalColors[i] = Color.white;
            }
        }
    }

    public void SetPossessionVisual(bool possessed)
    {
        if (_possessionRenderers == null || _originalColors == null)
            CachePossessionRenderers();

        for (int i = 0; i < _possessionRenderers.Length; i++)
        {
            Renderer renderer = _possessionRenderers[i];

            if (renderer == null)
                continue;

            Material material = renderer.sharedMaterial;

            if (material == null)
                continue;

            Color color = possessed ? Color.green : _originalColors[i];

            renderer.GetPropertyBlock(_propertyBlock);

            if (material.HasProperty(BaseColorID))
                _propertyBlock.SetColor(BaseColorID, color);
            else if (material.HasProperty(ColorID))
                _propertyBlock.SetColor(ColorID, color);

            renderer.SetPropertyBlock(_propertyBlock);
        }
    }

    public bool IsTargeting(Transform target)
    {
        return target != null &&
               _target != null &&
               _target.transform == target;
    }
}