using UnityEngine;

public class BestieCameraFollow : MonoBehaviour
{
    public Transform Target;
    private Camera cam;
    private void Start()
    {
        cam = gameObject.AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 12.5f; cam.backgroundColor = new Color(0.08f, 0.1f, 0.15f); cam.clearFlags = CameraClearFlags.SolidColor;
        transform.rotation = Quaternion.Euler(48, 0, 0);
    }
    private void LateUpdate()
    {
        if (Target == null) return;
        Vector3 desired = Target.position + new Vector3(0, 15, -13);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 5f);
        transform.LookAt(Target.position + Vector3.up * 0.3f);
    }
}
