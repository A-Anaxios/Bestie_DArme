using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class BestieV28CombatFeedback : MonoBehaviour
{
    private BestieActor actor;
    private Renderer body;
    private Material bodyMat, backMat, fillMat;
    private Color originalColor = Color.white;
    private Transform barRoot, fill;
    private Camera cachedCamera;
    private Coroutine flashRoutine;

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            if (r != null && r.gameObject.name == "Body") { body = r; break; }

        if (body != null) { bodyMat = body.material; originalColor = bodyMat.color; }
        CreateBar();
    }

    private void LateUpdate()
    {
        if (actor == null || actor.Health <= 0f) return;
        if (cachedCamera == null) cachedCamera = Camera.main;
        if (barRoot != null)
        {
            barRoot.position = transform.position + Vector3.up * 2.35f;
            if (cachedCamera != null)
            {
                Vector3 look = barRoot.position - cachedCamera.transform.position;
                if (look.sqrMagnitude > 0.001f) barRoot.rotation = Quaternion.LookRotation(look, Vector3.up);
            }
        }
        if (fill != null)
        {
            float hp = actor.MaxHealth > 0f ? Mathf.Clamp01(actor.Health / actor.MaxHealth) : 0f;
            fill.localScale = new Vector3(hp, 1f, 1f);
            fill.localPosition = new Vector3(-0.5f * (1f - hp), 0f, -0.035f);
        }
    }

    public void OnDamaged()
    {
        if (bodyMat == null) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        bodyMat.color = new Color(1f, 0.2f, 0.14f);
        yield return new WaitForSeconds(0.12f);
        if (bodyMat != null) bodyMat.color = originalColor;
        flashRoutine = null;
    }

    private void CreateBar()
    {
        barRoot = new GameObject("V28 Health Bar").transform;
        GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bg.name = "Health Bar Background";
        bg.transform.SetParent(barRoot, false);
        bg.transform.localScale = new Vector3(1.08f, 0.12f, 0.06f);
        RemoveCollider(bg);

        GameObject fg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fg.name = "Health Bar Fill";
        fg.transform.SetParent(barRoot, false);
        fg.transform.localScale = new Vector3(1f, 0.075f, 0.035f);
        fg.transform.localPosition = new Vector3(0f, 0f, -0.035f);
        RemoveCollider(fg);
        fill = fg.transform;

        Shader shader = BestieV27Factory.FindLitShader();
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) return;

        backMat = new Material(shader);
        backMat.color = new Color(0.035f, 0.025f, 0.025f);
        bg.GetComponent<Renderer>().material = backMat;

        fillMat = new Material(shader);
        fillMat.color = actor != null && actor.IsPlayer
            ? new Color(0.25f, 0.82f, 0.36f)
            : new Color(0.86f, 0.24f, 0.20f);
        fg.GetComponent<Renderer>().material = fillMat;
    }

    private static void RemoveCollider(GameObject obj)
    {
        Collider c = obj.GetComponent<Collider>();
        if (c != null) Destroy(c);
    }

    private void OnDestroy()
    {
        if (bodyMat != null) Destroy(bodyMat);
        if (backMat != null) Destroy(backMat);
        if (fillMat != null) Destroy(fillMat);
        if (barRoot != null) Destroy(barRoot.gameObject);
    }
}
