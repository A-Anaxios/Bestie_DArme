using UnityEngine;

public class BestiePlayerController : MonoBehaviour
{
    private BestieActor actor; private Vector2 move; private Vector2 touchStart; private int moveFinger = -1;
    private float attackReady, ability1Ready, ability2Ready, ability3Ready;
    private void Awake() { actor = GetComponent<BestieActor>(); }
    private void Update()
    {
        if (BestieV27Game.Instance.GameOver) return;
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 0.01f) move = input.normalized;
        else if (Application.isMobilePlatform) ReadTouchMove();
        Vector3 direction = new Vector3(move.x, 0, move.y);
        if (direction.sqrMagnitude > 0.02f) { transform.position += direction.normalized * actor.Speed * Time.deltaTime; transform.forward = direction; }
        ClampArena();
        if (Input.GetMouseButtonDown(0) && !Application.isMobilePlatform) BasicAttack();
        if (Input.GetKeyDown(KeyCode.Space)) Dodge();
        if (Input.GetKeyDown(KeyCode.Alpha1)) Ability1(); if (Input.GetKeyDown(KeyCode.Alpha2)) Ability2(); if (Input.GetKeyDown(KeyCode.Alpha3)) Ability3();
    }
    private void ReadTouchMove()
    {
        move = Vector2.zero;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.position.x < Screen.width * 0.48f)
            {
                if (t.phase == TouchPhase.Began) { moveFinger = t.fingerId; touchStart = t.position; }
                if (t.fingerId == moveFinger && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) move = Vector2.ClampMagnitude((t.position - touchStart) / 95f, 1f);
                if (t.fingerId == moveFinger && (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)) { moveFinger = -1; move = Vector2.zero; }
            }
        }
    }
    private void ClampArena() { Vector3 p = transform.position; p.x = Mathf.Clamp(p.x, -10.5f, 10.5f); p.z = Mathf.Clamp(p.z, -8.5f, 8.5f); transform.position = p; }
    public void BasicAttack()
    {
        if (Time.time < attackReady) return; attackReady = Time.time + 0.55f;
        BestieActor target = FindTarget(2.5f, 0.15f); if (target != null) target.Damage(24);
        else { Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * 1.2f, 1.55f); foreach (var h in hits) { var a = h.GetComponent<BestieActor>(); if (a != null && !a.IsPlayer) a.Damage(24); } }
    }
    public void Ability1() { if (Time.time < ability1Ready) return; ability1Ready = Time.time + 5f; transform.position += transform.forward * 3.2f; var hits = Physics.OverlapSphere(transform.position, 2.3f); foreach (var h in hits) { var a = h.GetComponent<BestieActor>(); if (a != null && !a.IsPlayer) a.Damage(32); } }
    public void Ability2() { if (Time.time < ability2Ready) return; ability2Ready = Time.time + 8f; var hits = Physics.OverlapSphere(transform.position, 3.5f); foreach (var h in hits) { var a = h.GetComponent<BestieActor>(); if (a != null && !a.IsPlayer) a.Damage(38); } }
    public void Ability3() { if (Time.time < ability3Ready) return; ability3Ready = Time.time + 12f; actor.Heal(35); actor.Dodge(); }
    public void Dodge() { actor.Dodge(); transform.position += transform.forward * 2.2f; }
    private BestieActor FindTarget(float range, float arc)
    {
        BestieActor best = null; float score = float.MaxValue;
        foreach (var a in FindObjectsOfType<BestieActor>()) { if (a.IsPlayer || a.Health <= 0) continue; Vector3 d = a.transform.position - transform.position; if (d.magnitude <= range && Vector3.Dot(transform.forward, d.normalized) > arc && d.magnitude < score) { best = a; score = d.magnitude; } }
        return best;
    }
}
