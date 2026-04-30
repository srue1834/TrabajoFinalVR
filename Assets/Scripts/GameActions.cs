using UnityEngine;

public class GameActions : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");

        Application.Quit();

        // Solo para probar en Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}