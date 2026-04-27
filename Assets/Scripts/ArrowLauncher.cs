using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ArrowLauncher : MonoBehaviour
{
    [Header("Launch settings")]
    [SerializeField] private float _speed = 10f;



    private Rigidbody _rigidBody;
    private bool _inAir = false;
    private XRPullInteractable _pullInteractable;

    public bool HasBeenReleased { get; private set; } = false;

    private void Awake()
    {
        InitializeComponents();
        SetPhysics(false);

        HasBeenReleased = false;
    }

    private void InitializeComponents()
    {
        _rigidBody = GetComponent<Rigidbody>();
        if (_rigidBody == null)
        {
            Debug.LogError($"Rigidbody component no encontrado en flecha {gameObject.name}");
        }
    }

    public void Initialize(XRPullInteractable pullInteractable)
    {
        _pullInteractable = pullInteractable;
        _pullInteractable.PullActionReleased += Release;
    }

    private void OnDestroy()
    {
        if (_pullInteractable != null)
        {
            _pullInteractable.PullActionReleased -= Release;
        }
    }

    private void Release(float value)
    {
        if (_pullInteractable != null)
        {
            _pullInteractable.PullActionReleased -= Release;
        }

        gameObject.transform.parent = null;
        _inAir = true;
        HasBeenReleased = true;

        SetPhysics(true);

        Vector3 force = transform.forward * value * _speed;
        _rigidBody.AddForce(force, ForceMode.Impulse);

        StartCoroutine(RotateWithVelocity());
    }

    private IEnumerator RotateWithVelocity()
    {
        yield return new WaitForFixedUpdate();
        while(_inAir)
        {
            if (_rigidBody != null && _rigidBody.linearVelocity.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(_rigidBody.linearVelocity, transform.up);
            }
            yield return null;
        }
    }

    public void StopFlight()
    {
        _inAir = false;
        SetPhysics(false);
    }

    private void SetPhysics(bool usePhysics)
    {
        if (_rigidBody != null )
        {
            _rigidBody.useGravity = usePhysics; 
            _rigidBody.isKinematic = !usePhysics;
        }
    }

}
