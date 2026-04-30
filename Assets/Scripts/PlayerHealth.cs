using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHits = 5;
    private int currentHits = 0;
    private bool isDead = false;


    [Header("Knockback")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float knockbackDistance = 0.35f;
    [SerializeField] private float knockbackDuration = 0.12f;

    private Coroutine knockbackRoutine;

    [Header("UI Daño")]
    public Image damageOverlay;
    public float damageFlashAlpha = 0.45f;
    public float fadeSpeed = 2f;
    public float pulseScale = 1.05f;
    public float pulseDuration = 0.15f;

    [Header("UI Game Over")]
    public GameObject gameOverPanel;

    [Header("HUD")]
    [SerializeField] private GameHUD gameHUD;

    private Coroutine pulseRoutine;

    void Start()
    {
        Debug.Log("PlayerHealth iniciado");

        if (damageOverlay != null)
        {
            Color c = damageOverlay.color;
            c.a = 0f;
            damageOverlay.color = c;
            damageOverlay.rectTransform.localScale = Vector3.one;
            Debug.Log("DamageOverlay asignado correctamente");
        }
        else
        {
            Debug.LogWarning("DamageOverlay NO está asignado en PlayerHealth");
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            Debug.Log("GameOverPanel asignado correctamente");
        }
        else
        {
            Debug.LogWarning("GameOverPanel NO está asignado en PlayerHealth");
        }

        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        if (gameHUD != null)
        {
            gameHUD.UpdateHealth(currentHits, maxHits);
        }
    }

    void Update()
    {
        if (damageOverlay != null && damageOverlay.color.a > 0f && !isDead)
        {
            Color c = damageOverlay.color;
            c.a = Mathf.Lerp(c.a, 0f, Time.deltaTime * fadeSpeed);
            damageOverlay.color = c;
        }
    }

    public void TakeHit(Transform attacker = null)
    {
        if (isDead) return;

        currentHits++;
        Debug.Log("Golpe recibido. Total: " + currentHits + " / " + maxHits);

        if (gameHUD != null)
        {
            gameHUD.UpdateHealth(currentHits, maxHits);
        }

        ShowDamageEffect();

        if (attacker != null)
        {
            if (knockbackRoutine != null)
            {
                StopCoroutine(knockbackRoutine);
            }

            knockbackRoutine = StartCoroutine(PlayerKnockback(attacker));
        }

        if (currentHits >= maxHits)
        {
            Debug.Log("Se alcanzó el máximo de golpes. Ejecutando Die()");
            Die();
        }
    }

    void ShowDamageEffect()
    {
        if (damageOverlay == null)
        {
            Debug.LogWarning("No se puede mostrar daño porque damageOverlay es NULL");
            return;
        }

        Color c = damageOverlay.color;
        c.a = damageFlashAlpha;
        damageOverlay.color = c;

        if (pulseRoutine != null)
        {
            StopCoroutine(pulseRoutine);
        }

        pulseRoutine = StartCoroutine(PulseDamageOverlay());
    }

    IEnumerator PulseDamageOverlay()
    {
        if (damageOverlay == null) yield break;

        RectTransform rt = damageOverlay.rectTransform;

        Vector3 originalScale = Vector3.one;
        Vector3 targetScale = new Vector3(pulseScale, pulseScale, 1f);

        float timer = 0f;

        while (timer < pulseDuration)
        {
            timer += Time.deltaTime;
            float t = timer / pulseDuration;
            rt.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        timer = 0f;

        while (timer < pulseDuration)
        {
            timer += Time.deltaTime;
            float t = timer / pulseDuration;
            rt.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        rt.localScale = originalScale;
    }

    private IEnumerator PlayerKnockback(Transform attacker)
    {
        if (characterController == null || attacker == null)
            yield break;

        Vector3 direction = transform.position - attacker.position;
        direction.y = 0f;
        direction.Normalize();

        float elapsed = 0f;

        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;

            Vector3 movement = direction * (knockbackDistance / knockbackDuration) * Time.deltaTime;
            characterController.Move(movement);

            yield return null;
        }
    }


    void Die()
    {
        isDead = true;
        Debug.Log("Jugador muerto - entrando en Die()");

        if (gameHUD != null)
        {
            gameHUD.HideHUD();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("GameOverPanel activado");
        }
        else
        {
            Debug.LogWarning("No se pudo activar GameOverPanel porque es NULL");
        }

        Time.timeScale = 0f;
    }



    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}