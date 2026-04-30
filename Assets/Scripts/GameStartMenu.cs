using UnityEngine;
using UnityEngine.UI;

public class GameStartMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenu;

    [Header("Buttons")]
    public Button startButton;
    public Button quitButton;

    [Header("Scene")]
    public int startSceneIndex = 1;

    private void Start()
    {
        mainMenu.SetActive(true);

        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);

        if (SceneTransitionManager.singleton != null)
            SceneTransitionManager.singleton.GoToSceneAsync(startSceneIndex);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(startSceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}