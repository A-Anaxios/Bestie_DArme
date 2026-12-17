using UnityEngine;

public class BestieBotAI : MonoBehaviour
{
    private BestieActor actor; private float nextAttack; private float strafeSeed;
    private void Awake() { actor = GetComponent<BestieActor>(); strafeSeed = Random.Range(0f, 10f); }
    private void Update()
    {
        if (actor.Health <= 0 || BestieV27Game.Instance.GameOver || BestieV27Game.Instance.Player == null) return;
        Transform target = BestieV27Game.Instance.Player.transform;
        Vector3 delta = target.position - transform.position; delta.y = 0;
        float distance = delta.magnitude;
        if (distance > 1.65f)
        {
            Vector3 side = Vector3.Cross(Vector3.up, delta.normalized) * Mathf.Sin(Time.time * 1.4f + strafeSeed) * 0.18f;
            Vector3 dir = (delta.normalized + side).normalized;
            transform.position += dir * actor.Speed * 0.62f * Time.deltaTime;
            if (dir.sqrMagnitude > 0.01f) transform.forward = dir;
        }
        else if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + Random.Range(1.0f, 1.45f);
            BestieV27Game.Instance.Player.Damage(9f);
        }
        Vector3 p = transform.position; p.x = Mathf.Clamp(p.x, -10.5f, 10.5f); p.z = Mathf.Clamp(p.z, -8.5f, 8.5f); transform.position = p;
    }
}
