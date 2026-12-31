using UnityEngine;

// Camera isometrica ortografica che segue il bersaglio. Lo zoom dipende dalla mappa e dall'opzione "Distanza visiva".
public class BestieCameraFollow : MonoBehaviour
{
    public Transform Target;
    public float Zoom = 1f;
    private Camera cam;

    private void Start()
    {
        gameObject.tag = "MainCamera";
        cam = gameObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 12.5f * Zoom;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = RenderSettings.fogColor * 0.7f;
        gameObject.AddComponent<AudioListener>();
        transform.rotation = Quaternion.Euler(48f, 0f, 0f);
    }

    private void LateUpdate()
    {
        if (cam == null) return;
        BestieSettings st = BestieSettings.Instance;
        float want = 12.5f * Zoom * (st != null ? st.ViewDistance : 1f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, want, Time.unscaledDeltaTime * 6f);
        if (Target == null) return;
        Vector3 desired = Target.position + new Vector3(0f, 15f, -13f);
        transform.position = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * 5f);
        transform.LookAt(Target.position + Vector3.up * 0.3f);
    }
}
