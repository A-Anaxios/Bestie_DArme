using UnityEngine;

// Attore di gioco (personaggi, bot, Re, manichini): vita, squadra, invulnerabilita', knockback e morte.
public class BestieActor : MonoBehaviour
{
    public string HeroName;
    public bool IsPlayer, IsKing;
    public int Team;                        // 0 = squadra del giocatore, 1 = nemici
    public BestieCharacter Def;
    public float MaxHealth = 100f, Health = 100f, Speed = 4.2f;
    public float AttackDamage = 10f;        // danno dei colpi dei bot
    public float HitGrace = 0f;             // invulnerabilita' dopo un colpo subito (giocatore)

    private float invulnUntil, graceUntil, deathTime = -1f;
    private Vector3 knockVelocity;
    private BestieV28CombatFeedback feedback;
    private BestieBotAI bot;
    private BestiePlayerController controller;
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

    // Restituisce true solo se il danno e' stato applicato (non in schivata, non in finestra di grazia).
    public bool Damage(float amount, BestieActor source = null)
    {
        if (Health <= 0f || amount <= 0f) return false;
        float now = Time.time;
        if (now < invulnUntil || now < graceUntil) return false;

        CacheRefs();
        Health = Mathf.Max(0f, Health - amount);
        if (HitGrace > 0f) graceUntil = now + HitGrace;
        if (feedback != null) feedback.OnDamaged();
        if (IsPlayer)
        {
            if (controller == null) controller = GetComponent<BestiePlayerController>();
            if (controller != null) controller.OnDamaged();      // interrompe un'abilita' in preparazione (se interrompibile)
        }
        BestieDamageNumbers.Show(transform.position + Vector3.up * 2.7f, amount, Team == 0);
        if (IsPlayer) { BestieAudio.Sfx(BestieSfx.Hurt); BestieSettings.Vibrate(); }
        else BestieAudio.Sfx(BestieSfx.Hit);

        if (Health <= 0f)
        {
            deathTime = now;
            BestieV29Effects.Spark(transform.position + Vector3.up * 1f, 0.6f, 2.2f, 0.3f, new Color(1f, 0.85f, 0.4f));
            BestieMatch match = BestieMatch.Instance;
            if (match != null) match.ActorDied(this, source);
            // Il giocatore non viene distrutto: HUD e schermata dei risultati restano validi.
            if (!IsPlayer) Destroy(gameObject, 0.8f);
        }
        else if (bot != null)
        {
            bot.OnHit();
        }
        return true;
    }

    public void Dodge(float seconds) { invulnUntil = Mathf.Max(invulnUntil, Time.time + seconds); }

    public void Heal(float amount)
    {
        if (Health <= 0f) return;
        Health = Mathf.Min(MaxHealth, Health + Mathf.Max(0f, amount));
    }

    public void Knockback(Vector3 direction, float speed)
    {
        if (IsKing) return;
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
            transform.position = BestieMatch.ClampToArena(p);
            knockVelocity = Vector3.MoveTowards(knockVelocity, Vector3.zero, 14f * Time.deltaTime);
        }
    }
}
