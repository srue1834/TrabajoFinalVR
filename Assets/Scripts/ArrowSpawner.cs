using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ArrowSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _arrowPrefab;
    [SerializeField] private GameObject _notchPoint;
    [SerializeField] private float _spawnDelay = 1f;

    private XRPullInteractable _pullInteractable;
    private bool _arrowNotched = false;
    private GameObject _currentArrow = null;

    private void Start()
    {
        _pullInteractable = GetComponentInChildren<XRPullInteractable>();

        if (_pullInteractable != null)
        {
            _pullInteractable.PullActionReleased += NotchEmpty;
        }

        StartCoroutine(DelayedSpawn());
        _arrowNotched = true;
    }

    private void OnDestroy()
    {
        if (_pullInteractable != null)
        {
            _pullInteractable.PullActionReleased -= NotchEmpty;
        }
    }

    private void OnEnable()
    {
        if (!_arrowNotched && _currentArrow == null)
        {
            _arrowNotched = true;
            StartCoroutine(DelayedSpawn());
        }
    }

    private void OnDisable()
    {
        if (_currentArrow != null)
        {
            Destroy(_currentArrow);
            _currentArrow = null;
        }

        _arrowNotched = false;
    }

    private void NotchEmpty(float value)
    {
        _arrowNotched = false;
        _currentArrow = null;

        if (gameObject.activeInHierarchy)
        {
            _arrowNotched = true;
            StartCoroutine(DelayedSpawn());
        }
    }

    private IEnumerator DelayedSpawn()
    {
        yield return new WaitForSeconds(_spawnDelay);

        if (!gameObject.activeInHierarchy || _currentArrow != null)
            yield break;

        _currentArrow = Instantiate(_arrowPrefab, _notchPoint.transform);

        ArrowLauncher launcher = _currentArrow.GetComponent<ArrowLauncher>();

        if (launcher != null && _pullInteractable != null)
        {
            launcher.Initialize(_pullInteractable);
        }
    }
}