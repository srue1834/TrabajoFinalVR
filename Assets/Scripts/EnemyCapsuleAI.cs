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

    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyHealth = GetComponent<EnemyHealth>();

        animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                playerHealth = playerObj.GetComponent<PlayerHealth>();

                if (playerHealth == null)
                    playerHealth = playerObj.GetComponentInChildren<PlayerHealth>();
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
        if (enemyHealth != null)
        {
            if (enemyHealth.IsDead()) return;
            if (enemyHealth.IsBeingKnockedBack()) return;
        }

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

                if (animator != null)
                {
                    animator.SetBool("IsWalking", true);
                }
            }
            else
            {
                agent.isStopped = true;

                if (animator != null)
                {
                    animator.SetBool("IsWalking", false);
                }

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

        if (animator != null)
        {
            animator.SetBool("IsWalking", false );
            animator.ResetTrigger("Hit");
            animator.SetTrigger("Attack");
        }

        if (playerHealth != null)
        {
            playerHealth.TakeHit(transform);
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}