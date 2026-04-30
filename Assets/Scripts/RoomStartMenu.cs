using UnityEngine;

public class RoomStartMenu : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject locomotionSystem;

    private void Start()
    {
        menuPanel.SetActive(true);

        if (locomotionSystem != null)
            locomotionSystem.SetActive(false);
    }

    public void StartGame()
    {
        menuPanel.SetActive(false);

        if (locomotionSystem != null)
            locomotionSystem.SetActive(true);
    }
}