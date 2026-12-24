using System.Collections.Generic;
using UnityEngine;

// IA dei bot (alleati e nemici): scelgono il bersaglio piu' vicino della squadra avversaria, si avvicinano senza
// attraversarlo, girano di lato, alternano attacchi e pause. Ogni attacco ha un segnale visivo schivabile.
public class BestieBotAI : MonoBehaviour
{
    private enum State { Chase, Strafe, Windup, Recover, Stagger }

    private const float EngageDistance = 2.9f;
    private const float PreferredDistance = 2.3f;
    private const float MinTargetDistance = 1.4f;
    private const float MinBotDistance = 1.35f;
    private const float AttackRadius = 2.3f;
    private const float WindupSeconds = 0.6f;
    private const float StaggerSeconds = 0.22f;

    private static readonly Color DodgeColor = new Color(0.4f, 0.75f, 1f);
    private static readonly Color HitColor = new Color(1f, 0.3f, 0.2f);

    public bool Passive;                          // manichini: non si muovono e non attaccano

    private BestieActor actor;
    private BestieV28CombatFeedback feedback;
    private BestieActor target;
    private State state = State.Chase;
    private float stateUntil, nextAttackAt, strafeFlipAt, nextRetarget;
    private float strafeDir = 1f;
    private bool holdsSlot;
    private Vector3 home;
    private Transform telegraph;
    private Material telegraphMat;

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        feedback = GetComponent<BestieV28CombatFeedback>();
        home = transform.position;
        strafeDir = Random.value < 0.5f ? -1f : 1f;
        nextAttackAt = Time.time + Random.Range(1.2f, 2.8f);
        strafeFlipAt = Time.time + Random.Range(1.2f, 2.6f);
        CreateTelegraph();
    }

    private void CreateTelegraph()
    {
        Color c = actor.Team == 0 ? BestieSettings.FriendColor : BestieSettings.EnemyColor;
        GameObject d = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        d.name = "Telegraph";
        Collider col = d.GetComponent<Collider>();
        if (col != null) Destroy(col);
        Renderer r = d.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        Shader shader = BestieV27Factory.FindLitShader();
        if (shader != null)
        {
            telegraphMat = new Material(shader);
            telegraphMat.color = c;
            if (telegraphMat.HasProperty("_EmissionColor"))
            {
                telegraphMat.EnableKeyword("_EMISSION");
                telegraphMat.SetColor("_EmissionColor", c * 1.2f);
            }
            r.material = telegraphMat;
        }
        d.SetActive(false);
        telegraph = d.transform;
    }

    private BestieActor PickTarget(BestieMatch match, Vector3 pos)
    {
        List<BestieActor> foes = actor.Team == 0 ? match.Enemies : match.Allies;
        BestieActor best = null;
        float bestScore = float.MaxValue;
        for (int i = 0; i < foes.Count; i++)
        {
            BestieActor f = foes[i];
            if (f == null || f.IsDead) continue;
            Vector3 d = f.transform.position - pos;
            d.y = 0f;
            float score = d.sqrMagnitude;
            if (f.IsKing && actor.Team == 1) score *= 0.25f;     // i nemici puntano volentieri al Re
            if (score < bestScore) { bestScore = score; best = f; }
        }
        return best;
    }

    private void Update()
    {
        BestieMatch match = BestieMatch.Instance;
        if (match == null || actor == null || Passive) return;
        if (actor.IsDead || match.Over || match.Paused)
        {
            if (state == State.Windup && (actor.IsDead || match.Over)) CancelWindup(match);
            return;
        }

        float now = Time.time;
        Vector3 pos = transform.position;
        if (target == null || target.IsDead || now >= nextRetarget)
        {
            target = PickTarget(match, pos);
            nextRetarget = now + 0.35f;
        }

        Vector3 move = Vector3.zero;
        Vector3 dir = transform.forward;
        float dist = 0f;
        float speed = actor.Speed * 0.62f;

        if (target == null)
        {
            Vector3 toHome = home - pos; toHome.y = 0f;
            if (toHome.magnitude > 1.5f) move = toHome.normalized * speed;
            if (state == State.Windup) CancelWindup(match);
        }
        else
        {
            Vector3 targetPos = target.transform.position;
            Vector3 toTarget = targetPos - pos; toTarget.y = 0f;
            dist = toTarget.magnitude;
            dir = dist > 0.001f ? toTarget / dist : transform.forward;

            if (state == State.Strafe && now >= strafeFlipAt)
            {
                strafeDir = -strafeDir;
                strafeFlipAt = now + Random.Range(1.2f, 2.6f);
            }
            Vector3 tangent = new Vector3(-dir.z, 0f, dir.x) * strafeDir;

            if (state == State.Chase)
            {
                if (dist <= EngageDistance) EnterStrafe(now);
                else move = dir * speed;
            }
            else if (state == State.Strafe)
            {
                if (dist > EngageDistance + 1f) state = State.Chase;
                else
                {
                    float radial = Mathf.Clamp(dist - PreferredDistance, -1f, 1f);
                    move = (tangent * 0.8f + dir * (radial * 0.9f)) * (speed * 0.8f);
                    if (now >= nextAttackAt && dist <= EngageDistance && match.AttackSlots[actor.Team] < BestieMatch.MaxAttackersPerTeam)
                        BeginWindup(match, now, pos);
                }
            }
            else if (state == State.Windup)
            {
                if (now >= stateUntil) Strike(match, now, dist);
                else UpdateTelegraph(now, pos);
            }
            else if (state == State.Recover)
            {
                if (now >= stateUntil) { if (dist > EngageDistance) state = State.Chase; else EnterStrafe(now); }
                else move = (tangent * 0.5f - dir * 0.25f) * (speed * 0.6f);
            }
            else
            {
                if (now >= stateUntil) { if (dist > EngageDistance) state = State.Chase; else EnterStrafe(now); }
            }

            // Non attraversa il bersaglio.
            Vector3 away = pos - targetPos; away.y = 0f;
            float pd = away.magnitude;
            if (pd < MinTargetDistance)
            {
                if (pd > 0.001f) pos += away / pd * (MinTargetDistance - pd);
                else pos -= dir * MinTargetDistance;
            }
        }

        if (move.sqrMagnitude > 0f) pos += move * Time.deltaTime;
        if (target != null && dist > 0.001f) transform.forward = dir;

        pos = Separate(match.Allies, pos);
        pos = Separate(match.Enemies, pos);
        transform.position = BestieMatch.ClampToArena(pos);
    }

    private Vector3 Separate(List<BestieActor> list, Vector3 pos)
    {
        for (int i = 0; i < list.Count; i++)
        {
            BestieActor o = list[i];
            if (o == null || o == actor || o == target || o.IsDead) continue;
            Vector3 d = pos - o.transform.position;
            d.y = 0f;
            float m = d.magnitude;
            if (m < MinBotDistance && m > 0.001f) pos += d / m * ((MinBotDistance - m) * 0.5f);
        }
        return pos;
    }

    private void EnterStrafe(float now)
    {
        state = State.Strafe;
        strafeFlipAt = now + Random.Range(1.2f, 2.6f);
    }

    private void BeginWindup(BestieMatch match, float now, Vector3 pos)
    {
        state = State.Windup;
        stateUntil = now + WindupSeconds;
        match.AttackSlots[actor.Team]++;
        holdsSlot = true;
        if (telegraph != null) telegraph.gameObject.SetActive(true);
        if (feedback != null) feedback.SetTelegraph(true);
        UpdateTelegraph(now, pos);
    }

    // Il disco cresce fino al raggio del colpo: area e tempo rimasto sono leggibili.
    private void UpdateTelegraph(float now, Vector3 pos)
    {
        if (telegraph == null) return;
        float t = Mathf.Clamp01(1f - (stateUntil - now) / WindupSeconds);
        float diameter = Mathf.Lerp(1.2f, AttackRadius * 2f, t);
        telegraph.position = new Vector3(pos.x, 0.05f, pos.z);
        telegraph.localScale = new Vector3(diameter, 0.03f, diameter);
    }

    // Un solo colpo per attacco: danno solo se il bersaglio e' nel raggio e non e' invulnerabile.
    private void Strike(BestieMatch match, float now, float dist)
    {
        ReleaseSlot(match);
        HideTelegraph();
        state = State.Recover;
        stateUntil = now + Random.Range(0.7f, 1.1f);
        nextAttackAt = now + Random.Range(1.5f, 2.5f);
        BestieAudio.Sfx(BestieSfx.Swing);

        Color ringColor = actor.Team == 0 ? BestieSettings.FriendColor : BestieSettings.EnemyColor;
        BestieV29Effects.Ring(transform.position, AttackRadius, AttackRadius * 2.3f, 0.16f, ringColor);
        if (target == null || target.IsDead || dist > AttackRadius + 0.3f) return;

        Vector3 hitPoint = target.transform.position + Vector3.up * 1f;
        bool dodged = target.Invulnerable;
        if (target.Damage(actor.AttackDamage, actor)) BestieV29Effects.Spark(hitPoint, 0.5f, 1.5f, 0.2f, HitColor);
        else if (dodged) BestieV29Effects.Spark(hitPoint, 0.4f, 1.8f, 0.25f, DodgeColor);
    }

    // Chiamato da BestieActor quando il bot e' colpito e resta in vita: interrompe l'attacco e lo stordisce.
    public void OnHit()
    {
        BestieMatch match = BestieMatch.Instance;
        if (state == State.Windup) CancelWindup(match);
        state = State.Stagger;
        stateUntil = Time.time + StaggerSeconds;
        nextAttackAt = Mathf.Max(nextAttackAt, Time.time + 0.8f);
    }

    private void CancelWindup(BestieMatch match)
    {
        ReleaseSlot(match);
        HideTelegraph();
        state = State.Recover;
        stateUntil = Time.time + 0.5f;
    }

    private void HideTelegraph()
    {
        if (telegraph != null && telegraph.gameObject.activeSelf) telegraph.gameObject.SetActive(false);
        if (feedback != null) feedback.SetTelegraph(false);
    }

    private void ReleaseSlot(BestieMatch match)
    {
        if (!holdsSlot) return;
        holdsSlot = false;
        if (match != null) match.AttackSlots[actor.Team] = Mathf.Max(0, match.AttackSlots[actor.Team] - 1);
    }

    private void OnDestroy()
    {
        ReleaseSlot(BestieMatch.Instance);
        if (telegraph != null) Destroy(telegraph.gameObject);
        if (telegraphMat != null) Destroy(telegraphMat);
    }
}
