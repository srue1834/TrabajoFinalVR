using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyCapsuleAI : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 4f;
    public float stopDistance = 1.5f;
    public float wakeUpTime = 1.5f;
    public float moveSpeed = 2.5f;

    [Header("Ataque")]
    public float attackRange = 1.8f;
    public float attackCooldown = 1.2f;

    private NavMeshAgent agent;
    private bool isSleeping = true;
    private bool isWakingUp = false;
    private bool isChasing = false;
    private bool canAttack = true;

    private PlayerHealth playerHealth;
    private EnemyHealth enemyHealth;

    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                playerHealth = playerObj.GetComponent<PlayerHealth>();
            }
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stopDistance;
            agent.isStopped = true;
        }
    }

    void Update()
    {
        if (enemyHealth != null && enemyHealth.IsDead()) return;
        if (player == null || agent == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (isSleeping && !isWakingUp && distance <= detectionRadius)
        {
            StartCoroutine(WakeUp());
        }

        if (isChasing)
        {
            if (distance > attackRange)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            else
            {
                agent.isStopped = true;

                Vector3 lookPos = player.position - transform.position;
                lookPos.y = 0f;

                if (lookPos != Vector3.zero)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(lookPos),
                        Time.deltaTime * 5f
                    );
                }

                if (canAttack)
                {
                    StartCoroutine(AttackPlayer());
                }
            }
        }
    }

    IEnumerator WakeUp()
    {
        isSleeping = false;
        isWakingUp = true;

        Debug.Log(gameObject.name + " detectó al jugador y se está despertando...");

        yield return new WaitForSeconds(wakeUpTime);

        isWakingUp = false;
        isChasing = true;
        agent.isStopped = false;

        Debug.Log(gameObject.name + " ahora está persiguiendo al jugador.");
    }

    IEnumerator AttackPlayer()
    {
        canAttack = false;

        Debug.Log(gameObject.name + " golpeó al jugador");

        if (playerHealth != null)
        {
            playerHealth.TakeHit();
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}