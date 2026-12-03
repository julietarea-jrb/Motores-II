using UnityEngine;

public class PlayerAutoAim : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float _detectionRadius = 12f;
    [SerializeField] private LayerMask _enemyLayer;

    [Header("Aim")]
    [SerializeField] private float _neutralAimDistance = 5f;
    [SerializeField] private float _aimSpeed = 35f;
    [SerializeField] private float _reticleHeightOffset = 0.2f;

    [Header("Reticle")]
    [SerializeField] private Transform _reticle;

    private Transform _muzzle;
    private EnemyBase _currentTarget;

    public EnemyBase CurrentTarget => _currentTarget;

    public Vector3 AimDirection { get; private set; }

    public void Initialize(Transform muzzle)
    {
        _muzzle = muzzle;

        SetNeutralPosition();
        AimDirection = GetNeutralDirection();
    }

    public void RefreshAim()
    {
        if (_muzzle == null || _reticle == null)
            return;

        FindClosestEnemy();

        Vector3 destination;

        if (_currentTarget != null)
        {
            destination = _currentTarget.transform.position;
        }
        else
        {
            destination = transform.position +
                          GetNeutralDirection() * _neutralAimDistance;
        }

        if (_currentTarget != null)
        {
            destination.y = _currentTarget.transform.position.y + _reticleHeightOffset;
        }
        else
        {
            destination.y = transform.position.y + _reticleHeightOffset;
        }

        Vector3 currentPosition = _reticle.position;

        Vector3 newPosition = Vector3.MoveTowards(
            currentPosition,
            destination,
            _aimSpeed * Time.deltaTime
        );

        _reticle.position = newPosition;

        // Dirección de disparo horizontal hacia la mira.
        Vector3 shootDirection = _reticle.position - _muzzle.position;
        shootDirection.y = 0f;

        if (shootDirection.sqrMagnitude > 0.001f)
            AimDirection = shootDirection.normalized;
    }

    private void FindClosestEnemy()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position,_detectionRadius, _enemyLayer);

        EnemyBase closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider enemyCollider in enemies)
        {
            EnemyBase enemy = enemyCollider.GetComponentInParent<EnemyBase>();

            if (enemy == null || enemy.IsDead ||
                !enemy.gameObject.activeInHierarchy)
                continue;

            Vector3 difference =
                enemy.transform.position - transform.position;

            difference.y = 0f;

            float distance = difference.sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        _currentTarget = closestEnemy;
    }

    private Vector3 GetNeutralDirection()
    {
        Vector3 forward = _muzzle != null? _muzzle.forward: transform.forward;

        forward.y = 0f;

        return forward.sqrMagnitude > 0.001f? forward.normalized: transform.forward;
    }

    private void SetNeutralPosition()
    {
        if (_reticle == null)
            return;

        Vector3 position = transform.position + GetNeutralDirection() * _neutralAimDistance;

        position.y = transform.position.y + _reticleHeightOffset;

        _reticle.position = position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}