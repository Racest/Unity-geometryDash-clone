using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Target")]
    public Transform Target;

    [Header("Offsets")]
    public float XOffset = 0f;
    public float YOffset = 15f;

    [Header("Dead Zones")]
    public float UpDeadZone = 3.5f;
    public float DownDeadZone = 1f;

    [Header("Movement")]
    public float FollowSpeed = 10f;

    private float currentY;

    void Start()
    {
        currentY = Target.position.y + YOffset;

        transform.position = new Vector3(
            Target.position.x + XOffset,
            currentY,
            -10f
        );
    }

    void LateUpdate()
    {
        if (Target == null)
            return;

        float targetY = Target.position.y + YOffset;

        // Move camera up only if player leaves the upper dead zone
        if (targetY > currentY + UpDeadZone)
        {
            float desiredY = targetY - UpDeadZone;
            currentY = Mathf.Lerp(currentY, desiredY, FollowSpeed * Time.deltaTime);
        }

        // Move camera down only if player leaves the lower dead zone
        else if (targetY < currentY - DownDeadZone)
        {
            float desiredY = targetY + DownDeadZone;
            currentY = Mathf.Lerp(currentY, desiredY, FollowSpeed * Time.deltaTime);
        }

        transform.position = new Vector3(
            Target.position.x + XOffset,
            currentY,
            -10f
        );
    }
}