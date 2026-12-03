using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class HealerEnemy : EnemyBase
{
    [Header("Possession")]
    [SerializeField] private int _possessionBonusLife = 10;
    [SerializeField] private int _possessionBonusDamage = 2;

    [Header("Possession Behaviour")]
    [SerializeField] private float _possessionCheckInterval = 3f;
    [SerializeField] private float _possessionInitialDelay = 2f;

    private float _possessionTimer;

    private BehaviourTreeEnemy _possessedEnemy;
    private bool _isPossessing;

    [Header("Healing")]
    [SerializeField] private EnemyTargetDetector _targetDetector;
    [SerializeField] private int _healLifePoints = 2;

    private EnemyBase _currentTarget;

    [Header("Energy Tree")]
    [SerializeField] private Transform _energyTree;
    [SerializeField] private TalismanSystem _talismanSystem;

    [Header("Possession Movement")]
    [SerializeField] private float _possessionMovementSpeed = 6f;
    [SerializeField] private float _possessionStealRange = 2f;
    [SerializeField] private float _possessionDeliveryRange = 2f;

    [Header("Circe Talisman Anchor")]
    [SerializeField] private Transform _talismanAnchor;

    private TalismanDefinition _possessionTalisman;
    private bool _isReturningToCirce;

    [SerializeField, Range(0f, 1f)]
    private float _healChance = 0.8f;

    [SerializeField]
    private float _healCheckInterval = 2f;

    private float _healTimer;
    private string _healingStatus = "";

    private enum CirceState
    {
        Healing,
        KeepingDistance,
        Possessing
    }

    private CirceState _currentState;

    public bool IsPossessing => _isPossessing;
    public BehaviourTreeEnemy PossessedEnemy => _possessedEnemy;

    protected override Entity _target => _currentTarget;

    public string CurrentStateText
    {
        get
        {
            if (IsDead)
                return "Muerta";

            if (_isPossessing)
            {
                return _possessedEnemy != null
                    ? $"Poseyendo a {_possessedEnemy.name}"
                    : "Poseyendo";
            }

            if (!string.IsNullOrEmpty(_healingStatus))
                return _healingStatus;

            return _currentState switch
            {
                CirceState.Healing => "Curando aliados",
                CirceState.KeepingDistance => "Manteniendo distancia",
                CirceState.Possessing => "Preparando posesión",
                _ => "Sin estado"
            };
        }
    }

    public void Init(
        EnemyTargetDetector targetDetector,
        TalismanSystem talismanSystem,
        Transform energyTree)
    {
        _targetDetector = targetDetector;
        _talismanSystem = talismanSystem;
        _energyTree = energyTree;
    }

    public override void OnCreated()
    {
        _talismanSystem?.RemoveAllTalismansFromEntity(this);

        _healTimer = _healCheckInterval;
        _possessionTimer = _possessionInitialDelay;
        _currentTarget = null;
        _possessedEnemy = null;
        _isPossessing = false;
        _currentState = CirceState.KeepingDistance;
        _possessionTalisman = null;
        _isReturningToCirce = false;
        _healingStatus = "";

        base.OnCreated();
    }

    protected virtual void Update()
    {
        if (IsDead)
            return;

        if (_isPossessing)
        {
            if (_possessedEnemy == null ||
                _possessedEnemy.IsDead ||
                !_possessedEnemy.gameObject.activeInHierarchy)
            {
                EndPossession();
                return;
            }

            PossessionMovementBehaviour();
            return;
        }

        HealingBehaviour();

        switch (_currentState)
        {
            case CirceState.Healing:
                break;

            case CirceState.KeepingDistance:
                PossessionBehaviour();
                break;

            case CirceState.Possessing:
                break;
        }
    }

    protected override void OnPlayerDeath()
    {
        base.OnPlayerDeath();
        _currentTarget = null;
    }

    public override void Death()
    {
        Debug.Log("Circe murió");

        EndPossession();

        _talismanSystem?.RemoveAllTalismansFromEntity(this);

        _currentTarget = null;

        base.Death();
    }

    private bool CanPossess(BehaviourTreeEnemy enemy)
    {
        return enemy != null &&
               enemy != this &&
               enemy.gameObject.activeInHierarchy &&
               !enemy.IsDead &&
               !enemy.IsBehaviourSuspended;
    }

    public bool StartPossession(BehaviourTreeEnemy enemy)
    {
        if (_isPossessing || IsDead || !CanPossess(enemy))
            return false;

        if (_talismanSystem == null || _energyTree == null)
            return false;

        _possessionTalisman = _talismanSystem.GetTalismanToSteal();

        if (_possessionTalisman == null)
        {
            Debug.Log("[CIRCE] No hay talismanes para robar.");
            return false;
        }

        _possessedEnemy = enemy;
        _isPossessing = true;
        _isReturningToCirce = false;
        _currentState = CirceState.Possessing;

        _possessedEnemy.SuspendBehaviour();

        _possessedEnemy.ApplyPossessionBonus(
            _possessionBonusLife,
            _possessionBonusDamage
        );

        _possessedEnemy.SetPossessionVisual(true);

        Debug.Log(
            $"[CIRCE] Poseyó a {enemy.name}. " +
            $"Objetivo: {_possessionTalisman.TalismanName}"
        );

        return true;
    }

    public void EndPossession()
    {
        if (!_isPossessing)
            return;

        if (_possessedEnemy != null)
        {
            _possessedEnemy.RemovePossessionBonus();
            _possessedEnemy.SetPossessionVisual(false);

            if (!_possessedEnemy.IsDead &&
                _possessedEnemy.gameObject.activeInHierarchy)
            {
                _possessedEnemy.ResumeBehaviour();
            }

            Debug.Log("[CIRCE] Abandonó el cuerpo poseído.");
        }

        _possessedEnemy = null;
        _possessionTalisman = null;
        _isReturningToCirce = false;

        _isPossessing = false;
        _currentState = CirceState.KeepingDistance;
    }

    [ContextMenu("TEST / Poseer enemigo aleatorio")]
    private void TestPossession()
    {
        if (_isPossessing || IsDead || _targetDetector == null)
            return;

        List<BehaviourTreeEnemy> availableEnemies = new();

        foreach (EnemyBase enemy in _targetDetector.AllyList)
        {
            if (enemy == null || enemy == this)
                continue;

            if (enemy is not BehaviourTreeEnemy behaviourEnemy)
                continue;

            if (!CanPossess(behaviourEnemy))
                continue;

            availableEnemies.Add(behaviourEnemy);
        }

        if (availableEnemies.Count == 0)
        {
            Debug.Log("Circe no encontró enemigos disponibles para poseer.");
            return;
        }

        int randomIndex = Random.Range(0, availableEnemies.Count);

        StartPossession(availableEnemies[randomIndex]);
    }

    private void PossessionBehaviour()
    {
        if (_targetDetector == null)
        {
            Debug.LogWarning("[CIRCE] No hay EnemyTargetDetector asignado");
            return;
        }

        _possessionTimer -= Time.deltaTime;

        if (_possessionTimer > 0f)
            return;

        _possessionTimer = _possessionCheckInterval;

        Debug.Log("[CIRCE] Buscando enemigos para poseer...");

        List<BehaviourTreeEnemy> availableEnemies = new();

        List<EnemyBase> detectedEnemies = _targetDetector.enemiesInRange(transform);

        Debug.Log($"[CIRCE] Enemigos detectados: {detectedEnemies.Count}");

        foreach (EnemyBase enemy in detectedEnemies)
        {
            if (enemy is not BehaviourTreeEnemy behaviourEnemy)
            {
                Debug.Log($"[CIRCE] {enemy.name} no hereda de BehaviourTreeEnemy");
                continue;
            }

            bool canPossess = CanPossess(behaviourEnemy);

            Debug.Log(
                $"[CIRCE] {enemy.name} | " +
                $"Puede ser poseído: {canPossess} | " +
                $"Muerto: {enemy.IsDead} | " +
                $"Suspendido: {behaviourEnemy.IsBehaviourSuspended}"
            );

            if (!canPossess)
                continue;

            availableEnemies.Add(behaviourEnemy);
        }

        Debug.Log($"[CIRCE] Enemigos disponibles: {availableEnemies.Count}");

        if (availableEnemies.Count == 0)
            return;

        int randomIndex = Random.Range(0, availableEnemies.Count);

        BehaviourTreeEnemy selectedEnemy = availableEnemies[randomIndex];

        Debug.Log($"[CIRCE] Intentando poseer: {selectedEnemy.name}");

        bool success = StartPossession(selectedEnemy);

        Debug.Log($"[CIRCE] Resultado de StartPossession: {success}");
    }

    private void PossessionMovementBehaviour()
    {
        if (_possessedEnemy == null)
            return;

        Transform possessedTransform = _possessedEnemy.transform;

        Vector3 destination;

        if (!_isReturningToCirce)
        {
            destination = _energyTree.position;

            float distanceToTree = Vector3.Distance(
                possessedTransform.position,
                destination
            );

            if (distanceToTree <= _possessionStealRange)
            {
                _isReturningToCirce = true;

                Debug.Log(
                    "[CIRCE] El enemigo llegó al árbol. "
                    + "Regresando con el talismán."
                );

                return;
            }
        }
        else
        {
            destination = transform.position;

            float distanceToCirce = Vector3.Distance(
                possessedTransform.position,
                destination
            );

            if (distanceToCirce <= _possessionDeliveryRange)
            {
                DeliverTalisman();
                return;
            }
        }

        Vector3 direction = destination - possessedTransform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        direction.Normalize();

        possessedTransform.position +=
            direction * _possessionMovementSpeed * Time.deltaTime;

        possessedTransform.rotation = Quaternion.LookRotation(direction);
    }

    private void DeliverTalisman()
    {
        if (_possessionTalisman == null)
        {
            EndPossession();
            return;
        }

        bool transferred = _talismanSystem.TransferTalismanToEntity(
            _possessionTalisman,
            this,
            _talismanAnchor
        );

        if (transferred)
        {
            Debug.Log(
                "[CIRCE] Recibió el talismán: "
                + _possessionTalisman.TalismanName
            );
        }
        else
        {
            Debug.LogWarning(
                "[CIRCE] No se pudo transferir el talismán."
            );
        }

        EndPossession();
    }

    private void HealingBehaviour()
    {
        if (_targetDetector == null || _energyTree == null)
        {
            _healingStatus = "";
            return;
        }

        _healTimer -= Time.deltaTime;

        if (_healTimer > 0f)
            return;

        _healTimer = _healCheckInterval;

        List<EnemyBase> enemiesAttackingTree = new();

        foreach (EnemyBase enemy in _targetDetector.AllyList)
        {
            if (enemy == null ||
                enemy == this ||
                enemy.IsDead ||
                !enemy.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (!enemy.IsTargeting(_energyTree))
                continue;

            enemiesAttackingTree.Add(enemy);
        }

        if (enemiesAttackingTree.Count == 0)
        {
            _healingStatus = "";
            return;
        }

        if (Random.value > _healChance)
        {
            _healingStatus = "Buscando aliados para curar";
            return;
        }

        EnemyBase weakestEnemy = enemiesAttackingTree
            .OrderBy(enemy => enemy.CurrentLife)
            .FirstOrDefault();

        if (weakestEnemy == null)
        {
            _healingStatus = "";
            return;
        }

        if (weakestEnemy.CurrentLife >= weakestEnemy.MaxLife)
        {
            _healingStatus = "Aliados sin necesidad de curación";
            return;
        }

        weakestEnemy.RestoreHealth(_healLifePoints);

        _healingStatus = $"Curando a {weakestEnemy.name}";

        Debug.Log(
            $"[CIRCE] Curó a {weakestEnemy.name} por {_healLifePoints} puntos. " +
            $"Vida: {weakestEnemy.CurrentLife}/{weakestEnemy.MaxLife}"
        );
    }


}