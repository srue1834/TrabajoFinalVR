using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Collider))]
public class BowStringInteractable : UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable
{
    [Header("String Points")]
    [SerializeField] private Transform stringStart;
    [SerializeField] private Transform stringMiddle;
    [SerializeField] private Transform stringEnd;
    [SerializeField] private LineRenderer lineRenderer;

    [Header("Pull Settings")]
    [SerializeField] private Transform localSpaceReference;
    [SerializeField] private Vector3 localPullDirection = Vector3.back;
    [SerializeField] private float maxPullDistance = 0.5f;

    [Header("Events")]
    [SerializeField] private UnityEvent<float> pullAmountChanged;

    public float PullAmount { get; private set; }

    private UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor pullingInteractor;
    private Vector3 restLocalPosition;
    private Vector3 pullDirectionNormalized;

    protected override void Awake()
    {
        base.Awake();

        if (localSpaceReference == null)
            localSpaceReference = transform;

        pullDirectionNormalized = localPullDirection.sqrMagnitude > 0.0001f
            ? localPullDirection.normalized
            : Vector3.back;

        if (stringMiddle != null)
            restLocalPosition = localSpaceReference.InverseTransformPoint(stringMiddle.position);

        UpdateStringVisual();
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        pullingInteractor = args.interactorObject;
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        pullingInteractor = null;
        ResetString();
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);

        if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            return;

        if (pullingInteractor == null || stringMiddle == null || localSpaceReference == null)
            return;

        UpdatePull();
    }

    private void UpdatePull()
    {
        Transform attachTransform = pullingInteractor.GetAttachTransform(this);
        Vector3 localInteractorPosition = localSpaceReference.InverseTransformPoint(attachTransform.position);

        Vector3 fromRest = localInteractorPosition - restLocalPosition;
        float pullDistance = Mathf.Clamp(Vector3.Dot(fromRest, pullDirectionNormalized), 0f, maxPullDistance);

        Vector3 pulledLocalPosition = restLocalPosition + pullDirectionNormalized * pullDistance;
        stringMiddle.position = localSpaceReference.TransformPoint(pulledLocalPosition);

        PullAmount = maxPullDistance > 0f ? pullDistance / maxPullDistance : 0f;
        pullAmountChanged?.Invoke(PullAmount);

        UpdateStringVisual();
    }

    public void ResetString()
    {
        PullAmount = 0f;

        if (stringMiddle != null && localSpaceReference != null)
            stringMiddle.position = localSpaceReference.TransformPoint(restLocalPosition);

        pullAmountChanged?.Invoke(PullAmount);
        UpdateStringVisual();
    }

    private void UpdateStringVisual()
    {
        if (lineRenderer == null || stringStart == null || stringMiddle == null || stringEnd == null)
            return;

        if (lineRenderer.positionCount != 3)
            lineRenderer.positionCount = 3;

        lineRenderer.SetPosition(0, stringStart.position);
        lineRenderer.SetPosition(1, stringMiddle.position);
        lineRenderer.SetPosition(2, stringEnd.position);
    }
}
