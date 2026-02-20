using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.18f;
    [SerializeField] private float minX = 0.0f;
    [SerializeField] private float maxX = 60.0f;

    private Vector3 _velocity;

    public void Configure(Transform followTarget, float leftBound, float rightBound)
    {
        target = followTarget;
        minX = leftBound;
        maxX = rightBound;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        var desired = transform.position;
        desired.x = Mathf.Clamp(target.position.x + 2.5f, minX, maxX);
        desired.y = Mathf.Lerp(transform.position.y, target.position.y + 1.0f, 0.03f);

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);
    }
}
