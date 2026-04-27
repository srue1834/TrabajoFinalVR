using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BowRecall : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private XRInteractionManager interactionManager;
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private XRBaseInteractor leftHandInteractor;
    [SerializeField] private XRBaseInteractor rightHandInteractor;

    [Header("Botones para invocar")]
    [SerializeField] private InputActionReference recallLeftAction;
    [SerializeField] private InputActionReference recallRightAction;

    [Header("Ajustes")]
    [SerializeField] private Vector3 localPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 localRotationOffset = Vector3.zero;

    private XRBaseInteractor lastHandInteractor;
    private bool hasBeenGrabbedOnce = false;
    private bool isRecalling = false;

    private Rigidbody rb;
    private Collider[] bowColliders;
    private Renderer[] bowRenderers;

    private void Awake()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        if (interactionManager == null)
            interactionManager = FindFirstObjectByType<XRInteractionManager>();

        rb = GetComponent<Rigidbody>();
        bowColliders = GetComponentsInChildren<Collider>(true);
        bowRenderers = GetComponentsInChildren<Renderer>(true);
    }

    private void Reset()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }

        if (recallLeftAction != null)
            recallLeftAction.action.Enable();

        if (recallRightAction != null)
            recallRightAction.action.Enable();
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        if (recallLeftAction != null)
            recallLeftAction.action.Disable();

        if (recallRightAction != null)
            recallRightAction.action.Disable();
    }

    private void Update()
    {
        if (!hasBeenGrabbedOnce) return;

        if (recallLeftAction != null && recallLeftAction.action.WasPressedThisFrame())
        {
            RecallToHand(leftHandInteractor);
        }

        if (recallRightAction != null && recallRightAction.action.WasPressedThisFrame())
        {
            RecallToHand(rightHandInteractor);
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        XRBaseInteractor baseInteractor = args.interactorObject as XRBaseInteractor;

        if (baseInteractor != null)
        {
            lastHandInteractor = baseInteractor;
            hasBeenGrabbedOnce = true;
            isRecalling = false;

            ShowBow();

            Debug.Log("Arco tomado por: " + baseInteractor.gameObject.name);
        }
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (isRecalling)
            return;

        Debug.Log("Arco soltado y guardado");
        HideBow();
    }


    public void RecallToLastHand()
    {
        if (!hasBeenGrabbedOnce || lastHandInteractor == null) return;
        RecallToHand(lastHandInteractor);
    }

    public void RecallToHand(XRBaseInteractor handInteractor)
    {
        if (handInteractor == null)
        {
            Debug.LogWarning("handInteractor es null");
            return;
        }

        if (grabInteractable == null)
        {
            Debug.LogWarning("grabInteractable es null");
            return;
        }

        if (interactionManager == null)
        {
            Debug.LogWarning("interactionManager es null");
            return;
        }

        isRecalling = true;

        ShowBow();

        if (grabInteractable.isSelected)
        {
            var currentInteractor = grabInteractable.firstInteractorSelecting;
            if (currentInteractor != null)
            {
                interactionManager.SelectExit(
                    (IXRSelectInteractor)currentInteractor,
                    (IXRSelectInteractable)grabInteractable
                );
            }
        }

        Transform handTransform = handInteractor.transform;

        transform.position = handTransform.TransformPoint(localPositionOffset);
        transform.rotation = handTransform.rotation * Quaternion.Euler(localRotationOffset);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        interactionManager.SelectEnter(
            (IXRSelectInteractor)handInteractor,
            (IXRSelectInteractable)grabInteractable
        );

        lastHandInteractor = handInteractor;

        Debug.Log("Arco invocado a: " + handInteractor.gameObject.name);
    }

    private void HideBow()
    {
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
        }

        foreach (Collider col in bowColliders)
        {
            if (col != null)
                col.enabled = false;
        }

        foreach (Renderer rend in bowRenderers)
        {
            if (rend != null)
                rend.enabled = false;
        }

        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }
    private void ShowBow()
    {
        foreach (Renderer rend in bowRenderers)
        {
            if (rend != null)
                rend.enabled = true;
        }

        foreach (Collider col in bowColliders)
        {
            if (col != null)
                col.enabled = true;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}