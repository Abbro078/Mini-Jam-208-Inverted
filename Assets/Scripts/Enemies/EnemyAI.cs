using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(BaseEnemy))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float fleeDistance = 8f;

    private BaseEnemy baseEnemy;
    private NavMeshAgent agent;
    private Transform playerTransform;
    private bool isFleeing = false;
    private float fleeUpdateTimer = 0f;
    private const float FleeUpdateInterval = 0.3f;

    private void Awake()
    {
        baseEnemy = GetComponent<BaseEnemy>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        FindPlayer();
    }

    private void OnEnable()
    {
        if (baseEnemy != null && baseEnemy.stats != null)
            agent.speed = baseEnemy.stats.moveSpeed;

        if (playerTransform == null)
            FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerTransform = playerObj.transform;
    }

    private void Update()
    {
        if (playerTransform == null) return;

        if (isFleeing)
        {
            HandleFlee();
        }
        else
        {
            HandleChase();
        }
    }

    private bool isInAttackStance = false;

    /// <summary>True when the enemy is stopped and actively attacking the player.</summary>
    public bool IsInAttackStance => isInAttackStance;

    /// <summary>Current movement speed as reported by the NavMeshAgent (world units/sec).</summary>
    public float Speed => agent.velocity.magnitude;

    private void HandleChase()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer > baseEnemy.stats.stoppingDistance)
        {
            isInAttackStance = false;
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
        else
        {
            isInAttackStance = true;
            agent.isStopped = true;
            AimAtPlayer();

            if (baseEnemy.equippedWeapon != null)
                baseEnemy.equippedWeapon.TryShoot();
        }
    }

    private void HandleFlee()
    {
        fleeUpdateTimer -= Time.deltaTime;
        if (fleeUpdateTimer > 0f) return;
        fleeUpdateTimer = FleeUpdateInterval;

        agent.isStopped = false;

        Vector3 awayFromPlayer = (transform.position - playerTransform.position).normalized;
        Vector3 rawFleeTarget = transform.position + awayFromPlayer * fleeDistance;

        if (NavMesh.SamplePosition(rawFleeTarget, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            Vector3 perp = Vector3.Cross(awayFromPlayer, Vector3.up).normalized;
            Vector3 perpTarget = transform.position + perp * fleeDistance;
            if (NavMesh.SamplePosition(perpTarget, out NavMeshHit perpHit, fleeDistance, NavMesh.AllAreas))
            {
                agent.SetDestination(perpHit.position);
            }
        }
    }
    
    public void SetFleeing(bool flee)
    {
        isFleeing = flee;
        fleeUpdateTimer = 0f;

        if (!flee)
        {
            // Resume standard speed and immediately start chasing again
            agent.isStopped = false;
        }
    }

    private void AimAtPlayer()
    {
        Vector3 lookDirection = playerTransform.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
}
