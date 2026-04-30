using UnityEngine;
using UnityEngine.InputSystem;

public class BowToggle : MonoBehaviour
{
    [Header("Botón")]
    [SerializeField] private InputActionReference toggleAction;

    [Header("Visuales del arco")]
    [SerializeField] private GameObject bowRoot;

    private bool isVisible = true;

    private void Awake()
    {
        if (bowRoot == null)
            bowRoot = gameObject;
    }

    private void OnEnable()
    {
        if (toggleAction != null)
            toggleAction.action.Enable();
    }

    private void OnDisable()
    {
        if (toggleAction != null)
            toggleAction.action.Disable();
    }

    private void Update()
    {
        if (toggleAction != null && toggleAction.action.WasPressedThisFrame())
        {
            ToggleBow();
        }
    }

    private void ToggleBow()
    {
        isVisible = !isVisible;
        bowRoot.SetActive(isVisible);
    }
}