using UnityEngine;

public class TreeLizardGuardian : MonoBehaviour
{
    [Header("Desbloqueo")]
    [SerializeField] private string _upgradeId = "tree_lizard";

    [Header("Combate")]
    [SerializeField] private float _detectionRadius = 6f;
    [SerializeField] private int _attackDamage = 5;
    [SerializeField] private float _attackCooldown = 1.2f;
    [SerializeField] private LayerMask _enemyLayer;

    private float _nextAttackTime;

    private void Start()
    {
        bool unlocked = GameProgressManager.Instance != null &&
                        GameProgressManager.Instance.HasUpgrade(_upgradeId);

        gameObject.SetActive(unlocked);
    }

    private void Update()
    {
        if (Time.time < _nextAttackTime)
            return;

        EnemyBase target = FindClosestEnemy();
        if (target == null)
            return;

        RotateTowards(target.transform.position);
        target.TakeDamage(_attackDamage);
        _nextAttackTime = Time.time + _attackCooldown;
    }

    private EnemyBase FindClosestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _detectionRadius, _enemyLayer);
        EnemyBase closest = null;
        float minDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            EnemyBase enemy = hit.GetComponentInParent<EnemyBase>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy)
                continue;

            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = enemy;
            }
        }

        return closest;
    }

    private void RotateTowards(Vector3 targetPosition)
    {
        Vector3 dir = targetPosition - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}