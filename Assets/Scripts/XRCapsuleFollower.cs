using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class XRCapsuleFollower : MonoBehaviour
{
    [SerializeField] private Transform head;
    [SerializeField] private float additionalHeight = 0.2f;

    private CharacterController characterController;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (head == null) return;

        float headHeight = Mathf.Clamp(head.localPosition.y, 1f, 2f);
        characterController.height = headHeight + additionalHeight;

        Vector3 center = Vector3.zero;
        center.y = characterController.height / 2f;

        center.x = head.localPosition.x;
        center.z = head.localPosition.z;

        characterController.center = center;
    }
}