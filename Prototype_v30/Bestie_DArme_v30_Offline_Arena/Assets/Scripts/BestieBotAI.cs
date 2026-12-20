using UnityEngine;

// v29 - IA dei bot: si avvicinano senza attraversare il giocatore, girano di lato, alternano attacchi e pause.
// Ogni attacco ha un segnale visivo (disco rosso a terra + corpo arancione) prima del colpo, schivabile.
public class BestieBotAI : MonoBehaviour
{
    private enum State { Chase, Strafe, Windup, Recover, Stagger }

    private const float EngageDistance = 2.9f;      // sotto questa distanza il bot gira attorno al giocatore
    private const float PreferredDistance = 2.3f;
    private const float MinPlayerDistance = 1.4f;   // non attraversa mai il giocatore
    private const float MinBotDistance = 1.35f;
    private const float AttackRadius = 2.3f;
    private const float WindupSeconds = 0.6f;       // durata del segnale prima del colpo
    private const float StaggerSeconds = 0.22f;
    private const float AttackDamage = 10f;

    private static readonly Color StrikeColor = new Color(1f, 0.35f, 0.1f);
    private static readonly Color HitColor = new Color(1f, 0.3f, 0.2f);
    private static readonly Color DodgeColor = new Color(0.4f, 0.75f, 1f);
    private static readonly Color TelegraphDisc = new Color(1f, 0.12f, 0.05f);

    private BestieActor actor;
    private BestieV28CombatFeedback feedback;
    private State state = State.Chase;
    private float stateUntil, nextAttackAt, strafeFlipAt;
    private float strafeDir = 1f;
    private bool holdsSlot;
    private Transform telegraph;
    private Material telegraphMat;

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        feedback = GetComponent<BestieV28CombatFeedback>();
        strafeDir = Random.value < 0.5f ? -1f : 1f;
        nextAttackAt = Time.time + Random.Range(1.2f, 2.8f);
        strafeFlipAt = Time.time + Random.Range(1.2f, 2.6f);
        CreateTelegraph();
    }

    private void CreateTelegraph()
    {
        GameObject d = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        d.name = "V29 Telegraph";
        Collider c = d.GetComponent<Collider>();
        if (c != null) DestroyImmediate(c);
        Renderer r = d.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        Shader shader = BestieV27Factory.FindLitShader();
        if (shader != null)
        {
            telegraphMat = new Material(shader);
            telegraphMat.color = TelegraphDisc;
            if (telegraphMat.HasProperty("_EmissionColor"))
            {
                telegraphMat.EnableKeyword("_EMISSION");
                telegraphMat.SetColor("_EmissionColor", TelegraphDisc * 1.2f);
            }
            r.material = telegraphMat;
        }
        d.SetActive(false);
        telegraph = d.transform;
    }

    private void Update()
    {
        BestieV27Game game = BestieV27Game.Instance;
        if (game == null || actor == null) return;
        BestieActor playerActor = game.Player;
        if (actor.IsDead || game.GameOver || playerActor == null || playerActor.IsDead)
        {
            if (state == State.Windup) CancelWindup(game);
            return;
        }

        float now = Time.time;
        Vector3 pos = transform.position;
        Vector3 playerPos = playerActor.transform.position;
        Vector3 toPlayer = playerPos - pos;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;
        Vector3 dir = dist > 0.001f ? toPlayer / dist : transform.forward;

        if (state == State.Strafe && now >= strafeFlipAt)
        {
            strafeDir = -strafeDir;
            strafeFlipAt = now + Random.Range(1.2f, 2.6f);
        }
        Vector3 tangent = new Vector3(-dir.z, 0f, dir.x) * strafeDir;
        float speed = actor.Speed * 0.62f;
        Vector3 move = Vector3.zero;

        if (state == State.Chase)
        {
            if (dist <= EngageDistance) EnterStrafe(now);
            else move = dir * speed;
        }
        else if (state == State.Strafe)
        {
            if (dist > EngageDistance + 1f)
            {
                state = State.Chase;
            }
            else
            {
                float radial = Mathf.Clamp(dist - PreferredDistance, -1f, 1f);
                move = (tangent * 0.8f + dir * (radial * 0.9f)) * (speed * 0.8f);
                if (now >= nextAttackAt && dist <= EngageDistance && game.ActiveAttackers < BestieV27Game.MaxAttackers)
                    BeginWindup(game, now, pos);
            }
        }
        else if (state == State.Windup)
        {
            if (now >= stateUntil) Strike(game, playerActor, now, dist);
            else UpdateTelegraph(now, pos);
        }
        else if (state == State.Recover)
        {
            if (now >= stateUntil)
            {
                if (dist > EngageDistance) state = State.Chase; else EnterStrafe(now);
            }
            else
            {
                move = (tangent * 0.5f - dir * 0.25f) * (speed * 0.6f);
            }
        }
        else // Stagger
        {
            if (now >= stateUntil)
            {
                if (dist > EngageDistance) state = State.Chase; else EnterStrafe(now);
            }
        }

        if (move.sqrMagnitude > 0f) pos += move * Time.deltaTime;
        if (dist > 0.001f) transform.forward = dir;

        // Non attraversa il giocatore.
        Vector3 away = pos - playerPos;
        away.y = 0f;
        float pd = away.magnitude;
        if (pd < MinPlayerDistance)
        {
            if (pd > 0.001f) pos += away / pd * (MinPlayerDistance - pd);
            else pos -= dir * MinPlayerDistance;
        }

        // Non si sovrappone agli altri bot.
        for (int i = 0; i < game.Bots.Count; i++)
        {
            BestieActor o = game.Bots[i];
            if (o == null || o == actor || o.IsDead) continue;
            Vector3 d = pos - o.transform.position;
            d.y = 0f;
            float m = d.magnitude;
            if (m < MinBotDistance && m > 0.001f) pos += d / m * ((MinBotDistance - m) * 0.5f);
        }

        transform.position = BestieV27Game.ClampToArena(pos);
    }

    private void EnterStrafe(float now)
    {
        state = State.Strafe;
        strafeFlipAt = now + Random.Range(1.2f, 2.6f);
    }

    private void BeginWindup(BestieV27Game game, float now, Vector3 pos)
    {
        state = State.Windup;
        stateUntil = now + WindupSeconds;
        game.ActiveAttackers++;
        holdsSlot = true;
        if (telegraph != null) telegraph.gameObject.SetActive(true);
        if (feedback != null) feedback.SetTelegraph(true);
        UpdateTelegraph(now, pos);
    }

    // Il disco rosso cresce fino al raggio del colpo: il giocatore vede area e tempo rimasto.
    private void UpdateTelegraph(float now, Vector3 pos)
    {
        if (telegraph == null) return;
        float t = Mathf.Clamp01(1f - (stateUntil - now) / WindupSeconds);
        float diameter = Mathf.Lerp(1.2f, AttackRadius * 2f, t);
        telegraph.position = new Vector3(pos.x, 0.05f, pos.z);
        telegraph.localScale = new Vector3(diameter, 0.03f, diameter);
    }

    // Un solo colpo per attacco: danno solo se il giocatore e' nel raggio e non e' invulnerabile.
    private void Strike(BestieV27Game game, BestieActor player, float now, float dist)
    {
        ReleaseSlot(game);
        HideTelegraph();
        state = State.Recover;
        stateUntil = now + Random.Range(0.7f, 1.1f);
        nextAttackAt = now + Random.Range(1.5f, 2.5f);

        BestieV29Effects.Ring(transform.position, AttackRadius, AttackRadius * 2.3f, 0.16f, StrikeColor);
        if (dist <= AttackRadius + 0.3f)
        {
            Vector3 hitPoint = player.transform.position + Vector3.up * 1f;
            bool dodged = player.Invulnerable;
            if (player.Damage(AttackDamage)) BestieV29Effects.Spark(hitPoint, 0.5f, 1.5f, 0.2f, HitColor);
            else if (dodged) BestieV29Effects.Spark(hitPoint, 0.4f, 1.8f, 0.25f, DodgeColor);
        }
    }

    // Chiamato da BestieActor quando il bot viene colpito e resta in vita: interrompe l'attacco e lo stordisce.
    public void OnHit()
    {
        BestieV27Game game = BestieV27Game.Instance;
        if (state == State.Windup) CancelWindup(game);
        state = State.Stagger;
        stateUntil = Time.time + StaggerSeconds;
        nextAttackAt = Mathf.Max(nextAttackAt, Time.time + 0.8f);
    }

    private void CancelWindup(BestieV27Game game)
    {
        ReleaseSlot(game);
        HideTelegraph();
        state = State.Recover;
        stateUntil = Time.time + 0.5f;
    }

    private void HideTelegraph()
    {
        if (telegraph != null && telegraph.gameObject.activeSelf) telegraph.gameObject.SetActive(false);
        if (feedback != null) feedback.SetTelegraph(false);
    }

    private void ReleaseSlot(BestieV27Game game)
    {
        if (!holdsSlot) return;
        holdsSlot = false;
        if (game != null) game.ActiveAttackers = Mathf.Max(0, game.ActiveAttackers - 1);
    }

    private void OnDestroy()
    {
        ReleaseSlot(BestieV27Game.Instance);
        if (telegraph != null) Destroy(telegraph.gameObject);
        if (telegraphMat != null) Destroy(telegraphMat);
    }
}
