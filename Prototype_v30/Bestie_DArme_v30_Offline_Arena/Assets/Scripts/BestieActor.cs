using UnityEngine;

// v29 - Attore di gioco (Orso e bot): vita, invulnerabilita' temporanea, knockback e morte.
public class BestieActor : MonoBehaviour
{
    public string HeroName;
    public bool IsPlayer;
    public float MaxHealth = 100f, Health = 100f, Speed = 4.2f;
    // Secondi di invulnerabilita' dopo aver subito un colpo: evita danni multipli ravvicinati (usato dal giocatore).
    public float HitGrace = 0f;

    private float invulnUntil, graceUntil, deathTime = -1f;
    private Vector3 knockVelocity;
    private BestieV28CombatFeedback feedback;
    private BestieBotAI bot;
    private bool refsCached;

    public bool Invulnerable { get { return Time.time < invulnUntil; } }
    public bool IsDead { get { return Health <= 0f; } }

    private void CacheRefs()
    {
        if (refsCached) return;
        refsCached = true;
        feedback = GetComponent<BestieV28CombatFeedback>();
        bot = GetComponent<BestieBotAI>();
    }

    // Restituisce true solo se il danno e' stato davvero applicato (non in schivata, non in finestra di grazia).
    public bool Damage(float amount)
    {
        if (Health <= 0f || amount <= 0f) return false;
        float now = Time.time;
        if (now < invulnUntil || now < graceUntil) return false;

        CacheRefs();
        Health = Mathf.Max(0f, Health - amount);
        if (HitGrace > 0f) graceUntil = now + HitGrace;
        if (feedback != null) feedback.OnDamaged();

        if (Health <= 0f)
        {
            deathTime = now;
            BestieV29Effects.Spark(transform.position + Vector3.up * 1f, 0.6f, 2.2f, 0.3f, new Color(1f, 0.85f, 0.4f));
            BestieV27Game game = BestieV27Game.Instance;
            if (game != null) game.ActorDied(this);
            // Il giocatore non viene distrutto: HUD e schermata di fine partita devono restare validi.
            if (!IsPlayer) Destroy(gameObject, 0.8f);
        }
        else if (bot != null)
        {
            bot.OnHit();
        }
        return true;
    }

    public void Dodge(float seconds)
    {
        invulnUntil = Mathf.Max(invulnUntil, Time.time + seconds);
    }

    public void Heal(float amount)
    {
        if (Health <= 0f) return;
        Health = Mathf.Min(MaxHealth, Health + Mathf.Max(0f, amount));
    }

    public void Knockback(Vector3 direction, float speed)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        knockVelocity = direction.normalized * speed;
    }

    private void Update()
    {
        if (Health <= 0f)
        {
            float t = deathTime < 0f ? 1f : Mathf.Clamp01((Time.time - deathTime) / 0.8f);
            transform.localScale = Vector3.one * (1f - t);
            return;
        }
        if (knockVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 p = transform.position + knockVelocity * Time.deltaTime;
            transform.position = BestieV27Game.ClampToArena(p);
            knockVelocity = Vector3.MoveTowards(knockVelocity, Vector3.zero, 14f * Time.deltaTime);
        }
    }
}
