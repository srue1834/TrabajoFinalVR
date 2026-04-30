using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [Header("Enemy Icons")]
    [SerializeField] private Image[] enemyIcons;
    [SerializeField] private Sprite aliveDollSprite;
    [SerializeField] private Sprite deadDollSprite;

    [Header("Health Icons")]
    [SerializeField] private Image[] healthIcons;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    [Header("HUD Root")]
    [SerializeField] private GameObject topRightHUD;

    private void Start()
    {
        ShowHUD();
    }

    public void UpdateEnemyKills(int enemiesKilled)
    {
        for (int i = 0; i < enemyIcons.Length; i++)
        {
            enemyIcons[i].sprite = i < enemiesKilled ? deadDollSprite : aliveDollSprite;
        }
    }

    public void UpdateHealth(int currentHits, int maxHits)
    {
        int remainingHealth = Mathf.Max(maxHits - currentHits, 0);

        for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].sprite = i < remainingHealth ? fullHeartSprite : emptyHeartSprite;
        }
    }

    public void HideHUD()
    {
        if (topRightHUD != null)
            topRightHUD.SetActive(false);
    }

    public void ShowHUD()
    {
        if (topRightHUD != null)
            topRightHUD.SetActive(true);
    }
}