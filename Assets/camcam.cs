using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float SmoothSpeed = 5f;
    public Vector3 Offset = new Vector3(0f, 2f, -10f);

    void LateUpdate()
    {
        Vector3 DesiredPosition = Target.position + Offset;
        transform.position = Vector3.Lerp(transform.position, DesiredPosition, SmoothSpeed * Time.deltaTime);
    }
}