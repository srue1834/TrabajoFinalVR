using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHits = 3;
    private int currentHits = 0;
    private bool isDead = false;

    [Header("Knockback")]
    [SerializeField] private float knockbackDistance = 0.6f;
    [SerializeField] private float knockbackDuration = 0.15f;
    

    private NavMeshAgent agent;
    private Rigidbody rb;
    private EnemyCapsuleAI enemyAI;
    private bool isBeingKnockedBack = false;

    private GameWinManager winManager;

    private Animator animator;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        enemyAI = GetComponent<EnemyCapsuleAI>();
        animator = GetComponentInChildren<Animator>();

        winManager = FindFirstObjectByType<GameWinManager>();
    }

    public void TakeArrowHit(Vector3 hitFromPosition)
    {
        if (isDead || isBeingKnockedBack) return;

        currentHits++;

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
        Debug.Log(gameObject.name + " recibió flechazo. Total: " + currentHits + " / " + maxHits);

        if (currentHits >= maxHits)
        {
            Die();
        }
        else
        {
            StartCoroutine(ApplyKnockback(hitFromPosition));
        }
    }

    private IEnumerator ApplyKnockback(Vector3 hitFromPosition)
    {
        isBeingKnockedBack = true;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.updatePosition = false;
        }

        Vector3 direction = (transform.position - hitFromPosition).normalized;
        direction.y = 0f;

        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + direction * knockbackDistance;

        float elapsed = 0f;

        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / knockbackDuration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;

        if (!isDead && agent != null)
        {
            agent.Warp(transform.position);
            agent.updatePosition = true;
            agent.isStopped = false;
        }

        isBeingKnockedBack = false;
    }

    private void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " murió.");

        if (winManager != null)
        {
            winManager.RegisterEnemyKilled();
        }


        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("Die");
        }

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    
    public bool IsDead()
    {
        return isDead;
    }

    public bool IsBeingKnockedBack()
    {
        return isBeingKnockedBack;
    }
}