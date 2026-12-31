using UnityEngine;
public static class BestieV27Factory
{
    public static GameObject Cube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = name; o.transform.position = pos; o.transform.localScale = scale;
        Paint(o, color); return o;
    }

    public static Shader FindLitShader()
    {
        string[] names = { "Standard", "Legacy Shaders/Diffuse", "Universal Render Pipeline/Lit", "Sprites/Default", "Unlit/Color" };
        foreach (string n in names) { Shader s = Shader.Find(n); if (s != null) return s; }
        return null;
    }

    public static void Paint(GameObject o, Color color)
    {
        Shader shader = FindLitShader();
        if (shader == null) { Debug.LogError("Bestie D'Arme: shader non trovato."); return; }
        Material m = new Material(shader); m.color = color;
        Renderer r = o.GetComponent<Renderer>(); if (r != null) r.material = m;
    }

    public static GameObject CreateHero(string name, Vector3 pos, Color color, bool player)
    {
        var root = new GameObject(name); root.transform.position = pos;
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body"; body.transform.SetParent(root.transform, false);
        body.transform.localPosition = Vector3.zero; body.transform.localScale = new Vector3(1.05f, 1.1f, 0.9f);
        Paint(body, color); Object.Destroy(body.GetComponent<Collider>());

        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head"; head.transform.SetParent(root.transform, false);
        head.transform.localPosition = new Vector3(0, 1.15f, 0.05f);
        head.transform.localScale = new Vector3(0.85f, 0.78f, 0.78f);
        Paint(head, color * 1.18f); Object.Destroy(head.GetComponent<Collider>());

        var ear1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ear1.name = "Ear Left"; ear1.transform.SetParent(root.transform, false);
        ear1.transform.localPosition = new Vector3(-0.3f, 1.65f, 0);
        ear1.transform.localScale = new Vector3(0.2f, 0.42f, 0.2f);
        Paint(ear1, color * 0.8f); Object.Destroy(ear1.GetComponent<Collider>());
        var ear2 = Object.Instantiate(ear1, root.transform);
        ear2.name = "Ear Right"; ear2.transform.localPosition = new Vector3(0.3f, 1.65f, 0);

        var weapon = Cube("War hammer", pos + new Vector3(0.62f, 0.75f, 0.15f),
            new Vector3(0.18f, 1.05f, 0.18f), new Color(0.48f, 0.42f, 0.32f));
        weapon.transform.SetParent(root.transform, true);
        var hammerHead = Cube("Hammer head", weapon.transform.position + Vector3.up * 0.55f,
            new Vector3(0.72f, 0.34f, 0.4f), new Color(0.35f, 0.36f, 0.4f));
        hammerHead.transform.SetParent(root.transform, true);

        var actor = root.AddComponent<BestieActor>();
        actor.HeroName = name; actor.IsPlayer = player;
        root.AddComponent<BestieV28CombatFeedback>();
        var capsule = root.AddComponent<CapsuleCollider>();
        capsule.height = 2.3f; capsule.radius = 0.58f; capsule.center = new Vector3(0, 0.95f, 0);
        return root;
    }
}
