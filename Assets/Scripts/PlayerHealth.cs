using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxHits = 3;
    private int currentHits = 0;
    private bool isDead = false;

    [Header("UI Daño")]
    public Image damageOverlay;
    public float damageFlashAlpha = 0.45f;
    public float fadeSpeed = 2f;
    public float pulseScale = 1.05f;
    public float pulseDuration = 0.15f;

    [Header("UI Game Over")]
    public GameObject gameOverPanel;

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

    public void TakeHit()
    {
        if (isDead) return;

        currentHits++;
        Debug.Log("Golpe recibido. Total: " + currentHits + " / " + maxHits);

        ShowDamageEffect();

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

    void Die()
    {
        isDead = true;
        Debug.Log("Jugador muerto - entrando en Die()");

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