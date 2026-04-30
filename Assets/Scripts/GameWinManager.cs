using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWinManager : MonoBehaviour
{
    public int enemiesToWin = 3;
    private int enemiesKilled = 0;

    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameHUD gameHUD;

    private void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (gameHUD != null)
            gameHUD.UpdateEnemyKills(0);
    }

    public void RegisterEnemyKilled()
    {
        enemiesKilled++;

        Debug.Log("Enemigos eliminados: " + enemiesKilled + " / " + enemiesToWin);

        if (gameHUD != null)
            gameHUD.UpdateEnemyKills(enemiesKilled);

        if (enemiesKilled >= enemiesToWin)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        Debug.Log("¡Ganaste!");

        if (gameHUD != null)
        {
            gameHUD.HideHUD();
        }

        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}