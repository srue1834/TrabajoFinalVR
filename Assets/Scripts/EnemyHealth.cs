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
    [SerializeField] private float knockbackForce = 2.5f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private NavMeshAgent agent;
    private Rigidbody rb;
    private EnemyCapsuleAI enemyAI;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        enemyAI = GetComponent<EnemyCapsuleAI>();
    }

    public void TakeArrowHit(Vector3 hitFromPosition)
    {
        if (isDead) return;

        currentHits++;
        Debug.Log(gameObject.name + " recibió flechazo. Total: " + currentHits + " / " + maxHits);

        if (currentHits >= maxHits)
        {
            Die(hitFromPosition);
        }
        else
        {
            StartCoroutine(ApplyKnockback(hitFromPosition));
        }
    }

    private IEnumerator ApplyKnockback(Vector3 hitFromPosition)
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (rb != null)
        {
            Vector3 direction = (transform.position - hitFromPosition).normalized;
            direction.y = 0f;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(knockbackDuration);

        if (!isDead && agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
        }
    }

    private void Die(Vector3 hitFromPosition)
    {
        isDead = true;
        Debug.Log(gameObject.name + " murió.");

        if (enemyAI != null)
        {
            enemyAI.enabled = false;
        }

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        StartCoroutine(ApplyFinalKnockback(hitFromPosition));
    }

    private IEnumerator ApplyFinalKnockback(Vector3 hitFromPosition)
    {
        if (rb != null)
        {
            Vector3 direction = (transform.position - hitFromPosition).normalized;
            direction.y = 0f;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(knockbackDuration);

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
}