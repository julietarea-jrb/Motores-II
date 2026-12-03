using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ArcherEnemy : BehaviourTreeEnemy
{
    [Header("Energy Tree")]
    [SerializeField] private Transform _energyTree;
    [SerializeField] private float _energyDetectionRange = 30f;
    [SerializeField] private float _energyConsumptionRange = 3f;
    [SerializeField] private float _energyConsumptionInterval = 1f;
    [SerializeField] private int _energyDrainAmount = 5;

    [Tooltip("Conectar futuro sistema de energia")]
    [SerializeField] private UnityEvent _onEnergyConsumed;

    [Header("Combat")]
    [SerializeField] private int _attackDamage = 4;
    [SerializeField] private float _attackInterval = 2f;

    [Header("Movement")]
    [SerializeField] private float _patrolRadius = 12f;
    [SerializeField] private float _obstacleDetectionDistance = 2f;
    [SerializeField] private float _evadeDuration = 2f;
    [SerializeField] private float _evadeSpeedMultiplier = 0.65f;

    [Header("Barriers")]
    [SerializeField] private LayerMask _barrierLayer;
    [SerializeField] private float _barrierDetectionDistance = 2.5f;
    [SerializeField] private float _barrierBreakingTime = 5f;

    [Header("Last Curse")]
    [SerializeField] private float _cloudinessDuration = 6f;
    [SerializeField] private float _lastCursePreparationTime = 2f;
    private LastCurseEffectsController _lastCurseEffects;

    [Header("Debug Action Text")]
    [SerializeField] private TMPro.TextMeshPro _actionText;

    private bool _isPerformingLastCurse;
    private bool _hasPerformedLastCurse;

    private float _lastCurseTimer;

    //private bool _isConsumingEnergy;
    private bool _mustRetaliate;
    private bool _isBreakingBarrier;
    private bool _isEvading;

    private float _consumptionTimer;
    private float _nextAttackTime;
    private float _barrierTimer;
    private float _evadeTimer;

    private Barrier _currentBarrier;
    private Vector3 _evadeDirection;
    private Vector3 _patrolDestination;
    private Vector3 _initialPosition;

    private bool _hasPatrolDestination;

    public void Init(PlayerTargetSelector targetSelector,Transform energyTree,LastCurseEffectsController lastCurseEffects)
    {
        _targetSelector = targetSelector;
        _energyTree = energyTree;
        _lastCurseEffects = lastCurseEffects;
    }

    public override void OnCreated()
    {
        base.OnCreated();

        _isPerformingLastCurse = false;
        _hasPerformedLastCurse = false;
        _lastCurseTimer = 0f;

        if (_actionText != null)
        {
            _actionText.text = "";
            _actionText.gameObject.SetActive(false);
        }
    }

    protected override void Update()
    {
        if (IsBehaviourSuspended)
            return;

        if (_isPerformingLastCurse)
        {
            LastCurseBehaviour();
            return;
        }

        base.Update();
    }

    protected override INode BuildBehaviourTree()
    {
        return new SelectorNode(new List<INode>
    {
        // 1. Si fue atacado, prioriza defenderse.
        new SequenceNode(new List<INode>
        {
            new QuestionNode(() => _mustRetaliate),
            new QuestionNode(() => HasTarget()),
            new ActionNode(() => CombatBehaviour())
        }),

        // 2. Prioriza consumir energía del árbol.
        new SequenceNode(new List<INode>
        {
            new QuestionNode(() => HasEnergyTree()),
            new ActionNode(() => EnergyBehaviour())
        }),

        // 3. Si no tiene árbol disponible, combate.
        new SequenceNode(new List<INode>
        {
            new QuestionNode(() => HasTarget()),
            new ActionNode(() => CombatBehaviour())
        }),

        // 4. Si no encuentra nada, patrulla.
        new ActionNode(() => PatrolBehaviour())
    });
    }

    // Daño.

    public override void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead || _isPerformingLastCurse)
            return;

        if (CurrentLife - damage <= 0 && !_hasPerformedLastCurse)
        {
            StartLastCurse();
            return;
        }

        base.TakeDamage(damage);

        if (!IsDead)
        {
            _mustRetaliate = true;

            //_isConsumingEnergy = false;
            _isBreakingBarrier = false;
            _currentBarrier = null;
            _barrierTimer = 0f;
            _isEvading = false;

            _hasPatrolDestination = false;
        }
    }

    private void StartLastCurse()
    {
        _isPerformingLastCurse = true;

        //_isConsumingEnergy = false;
        _mustRetaliate = false;
        _isBreakingBarrier = false;
        _isEvading = false;

        _currentBarrier = null;
        _hasPatrolDestination = false;

        _lastCurseTimer = _lastCursePreparationTime;

        if (_actionText != null)
        {
            _actionText.gameObject.SetActive(true);
            _actionText.text = "¡Lanzando última maldición!";
        }

        Debug.Log("PLUTO: PREPARANDO SU ÚLTIMA MALDICIÓN");
    }

    private void LastCurseBehaviour()
    {
        if (_hasPerformedLastCurse)
            return;

        _lastCurseTimer -= Time.deltaTime;

        if (_lastCurseTimer > 0f)
            return;

        _hasPerformedLastCurse = true;
        _isPerformingLastCurse = false;

        Debug.Log("PLUTO: ¡NUBOSIDAD ACTIVADA!");

        if (_actionText != null)
            _actionText.text = "¡NUBOSIDAD!";

        if (_lastCurseEffects != null)
        {
            _lastCurseEffects.Activate(_cloudinessDuration);
        }
        else
        {
            Debug.LogWarning(
                "PLUTO: No hay un LastCurseEffectsController asignado."
            );
        }

        // Ejecuta la muerte normal de Pluto.
        base.TakeDamage(CurrentLife);
    }

    // Combate.

    private NodeState CombatBehaviour()
    {
        if (_target == null || _target.IsDead)
        {
            _mustRetaliate = false;
            return NodeState.Failure;
        }

        //_isConsumingEnergy = false;

        NodeState obstacleState = HandleObstacles();

        if (obstacleState == NodeState.Running)
            return NodeState.Running;

        float distance = Vector3.Distance(
            transform.position,
            _target.transform.position
        );

        if (distance <= _attackRange)
        {
            if (Time.time >= _nextAttackTime)
            {
                _nextAttackTime = Time.time + _attackInterval;
                int damage = GetModifiedDamage(_attackDamage);
                _target.TakeDamage(damage);
            }

            return NodeState.Running;
        }

        MoveTowardsTarget();

        return NodeState.Running;
    }

    // Arbol de energia.

    private bool HasEnergyTree()
    {
        if (_energyTree == null)
            return false;

        float distance = Vector3.Distance(
            transform.position,
            _energyTree.position
        );

        return distance <= _energyDetectionRange;
    }

    private NodeState EnergyBehaviour()
    {
        if (_energyTree == null)
            return NodeState.Failure;

        TreeLife tree = _energyTree.GetComponent<TreeLife>();

        if (tree == null || tree.IsDead)
            return NodeState.Failure;

        float distance = Vector3.Distance(
            transform.position,
            _energyTree.position
        );

        if (distance <= _energyConsumptionRange)
        {
            //_isConsumingEnergy = true;
            _isEvading = false;

            RotateTowards(_energyTree.position);

            _consumptionTimer -= Time.deltaTime;

            if (_consumptionTimer <= 0f)
            {
                tree.ConsumeEnergy(_energyDrainAmount);

                _onEnergyConsumed?.Invoke();

                _consumptionTimer = _energyConsumptionInterval;
            }

            return NodeState.Running;
        }

        //_isConsumingEnergy = false;

        NodeState obstacleState = HandleObstacles();

        if (obstacleState == NodeState.Running)
            return NodeState.Running;

        MoveTowardsPosition(_energyTree.position, _enemySpeed);

        return NodeState.Running;
    }

    // Manejo de obstaculos.

    private NodeState HandleObstacles()
    {
        if (_isBreakingBarrier)
        {
            if (_currentBarrier == null ||
                !_currentBarrier.gameObject.activeInHierarchy)
            {
                _currentBarrier = null;
                _isBreakingBarrier = false;
                _barrierTimer = 0f;

                return NodeState.Failure;
            }

            _barrierTimer -= Time.deltaTime;

            RotateTowards(_currentBarrier.transform.position);

            Debug.Log("PLUTO - Tiempo restante para romper: " + _barrierTimer);

            if (_barrierTimer <= 0f)
            {
                Debug.Log("PLUTO - EJECUTANDO BREAK()");

                _currentBarrier.Break();

                Debug.Log("PLUTO - BREAK() EJECUTADO");

                _currentBarrier = null;
                _isBreakingBarrier = false;
                _barrierTimer = 0f;
            }

            return NodeState.Running;
        }

        if (_isEvading)
        {
            _evadeTimer -= Time.deltaTime;

            if (_evadeTimer <= 0f)
            {
                _isEvading = false;
                return NodeState.Failure;
            }

            MoveInDirection(
                _evadeDirection,
                _enemySpeed * _evadeSpeedMultiplier
            );

            return NodeState.Running;
        }

        Vector3 origin = transform.position + Vector3.up * 0.5f;

        float detectionDistance = _barrierDetectionDistance;

        if (Physics.Raycast(
            origin,
            transform.forward,
            out RaycastHit hit,
            detectionDistance))
        {
            Debug.Log("PLUTO DETECTÓ: " + hit.collider.name);

            Barrier barrier = hit.collider.GetComponentInParent<Barrier>();

            if (barrier != null)
            {
                Debug.Log("PLUTO ENCONTRÓ UNA BARRERA: " + barrier.name);

                _currentBarrier = barrier;
                _isBreakingBarrier = true;
                _barrierTimer = _barrierBreakingTime;

                return NodeState.Running;
            }

            Debug.Log("PLUTO: El objeto detectado no es una barrera.");

            StartEvading();

            return NodeState.Running;
        }

        return NodeState.Failure;
    }

    private void StartEvading()
    {
        _isEvading = true;
        _evadeTimer = _evadeDuration;

        float randomDirection = Random.value > 0.5f ? 1f : -1f;

        Vector3 right = transform.right * randomDirection;

        Vector3 forward = transform.forward * Random.Range(-0.5f, 0.5f);

        _evadeDirection = (right + forward).normalized;
    }

    // Patrulla.

    private NodeState PatrolBehaviour()
    {
        //_isConsumingEnergy = false;

        if (!_hasPatrolDestination ||
            Vector3.Distance(transform.position, _patrolDestination) < 1f)
        {
            SetNewPatrolDestination();
        }

        NodeState obstacleState = HandleObstacles();

        if (obstacleState == NodeState.Running)
            return NodeState.Running;

        MoveTowardsPosition(_patrolDestination, _enemySpeed);

        return NodeState.Running;
    }

    private void SetNewPatrolDestination()
    {
        Vector2 randomPoint = Random.insideUnitCircle * _patrolRadius;

        _patrolDestination = _initialPosition +
            new Vector3(randomPoint.x, 0f, randomPoint.y);

        _hasPatrolDestination = true;
    }

    // Movimiento.

    private void MoveTowardsPosition(Vector3 destination, float speed)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        transform.position += direction * speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void MoveInDirection(Vector3 direction, float speed)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        transform.position += direction * speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void RotateTowards(Vector3 destination)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            180f * Time.deltaTime
        );
    }

    // Reset.

    protected override void OnDisable()
    {
        base.OnDisable();

        //_isConsumingEnergy = false;
        _mustRetaliate = false;
        _isBreakingBarrier = false;
        _isEvading = false;

        _currentBarrier = null;
        _hasPatrolDestination = false;
    }
}