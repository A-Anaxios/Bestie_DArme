using UnityEngine;

// v29 - Controllo del giocatore: combo a 3 colpi, abilita' con cooldown, schivata con scatto e invulnerabilita'.
public class BestiePlayerController : MonoBehaviour
{
    // Combo: danni 20/25/35, il terzo colpo ha portata e arco maggiori.
    private static readonly float[] ComboDamage = { 20f, 25f, 35f };
    private static readonly float[] ComboRange = { 2.6f, 2.6f, 3.6f };
    private static readonly float[] ComboMinDot = { 0.35f, 0.35f, -0.25f };   // coseno dell'arco di colpo
    private static readonly float[] ComboLockout = { 0.38f, 0.42f, 0.70f };   // attesa minima prima del colpo successivo
    private static readonly float[] AbilityCooldown = { 5f, 8f, 12f };

    // Finestra per concatenare il colpo successivo: parte quando il colpo e' di nuovo disponibile.
    // Dal colpo precedente passano quindi circa 1,1 s (0,38 + 0,7 oppure 0,42 + 0,7).
    private const float ComboWindowAfterLockout = 0.7f;
    private const float InputBuffer = 0.18f;
    private const float HitRadius = 0.5f;
    private const float AimAssistRange = 3.4f;
    private const float DodgeCooldown = 0.9f;
    private const float DodgeInvulnerability = 0.55f;
    private const float DashDuration = 0.12f;
    private const float DashSpeed = 18f;
    private const float FinisherKnockback = 7f;

    private static readonly Color SlashLight = new Color(0.85f, 0.95f, 1f);
    private static readonly Color SlashMid = new Color(0.55f, 0.85f, 1f);
    private static readonly Color FinisherColor = new Color(1f, 0.5f, 0.1f);
    private static readonly Color SparkColor = new Color(1f, 0.92f, 0.55f);
    private static readonly Color HealColor = new Color(0.3f, 1f, 0.45f);
    private static readonly Color DodgeColor = new Color(0.4f, 0.75f, 1f);

    private BestieActor actor;
    private BestieV29Input controls;
    private BestieV27Game game;

    private int comboStep;
    private float nextAttackAt, comboExpireAt, bufferedUntil, lastLockout = 0.38f, finisherFlashUntil;
    private float dodgeReadyAt, dashUntil;
    private Vector3 dashDir;
    private readonly float[] abilityReadyAt = new float[3];

    // ---- Stato letto dall'HUD ----
    public int ComboCount { get { return (comboStep > 0 && Time.time <= comboExpireAt) ? comboStep : 0; } }
    public bool FinisherFlash { get { return Time.time < finisherFlashUntil; } }
    public float ComboWindow01
    {
        get
        {
            if (ComboCount == 0) return 0f;
            return Mathf.Clamp01((comboExpireAt - Time.time) / (ComboWindowAfterLockout + lastLockout));
        }
    }

    public float CooldownRemaining(int button)
    {
        float now = Time.time;
        float r;
        switch (button)
        {
            case BestieV29Input.ButtonAttack: r = nextAttackAt - now; break;
            case BestieV29Input.ButtonDodge: r = dodgeReadyAt - now; break;
            case BestieV29Input.ButtonAbility1: r = abilityReadyAt[0] - now; break;
            case BestieV29Input.ButtonAbility2: r = abilityReadyAt[1] - now; break;
            case BestieV29Input.ButtonAbility3: r = abilityReadyAt[2] - now; break;
            default: r = 0f; break;
        }
        return r > 0f ? r : 0f;
    }

    public float CooldownDuration(int button)
    {
        switch (button)
        {
            case BestieV29Input.ButtonAttack: return lastLockout;
            case BestieV29Input.ButtonDodge: return DodgeCooldown;
            case BestieV29Input.ButtonAbility1: return AbilityCooldown[0];
            case BestieV29Input.ButtonAbility2: return AbilityCooldown[1];
            case BestieV29Input.ButtonAbility3: return AbilityCooldown[2];
            default: return 1f;
        }
    }

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        game = BestieV27Game.Instance;
        controls = game != null ? game.Controls : null;
    }

    private void Update()
    {
        if (game == null || controls == null) return;
        if (game.GameOver || actor.IsDead) { DiscardInput(); return; }

        float now = Time.time;

        // Ogni pressione di un pulsante genera un solo evento (flag consumato subito).
        if (controls.AttackPressed) { controls.AttackPressed = false; TryAttack(now); }
        if (controls.DodgePressed) { controls.DodgePressed = false; TryDodge(now); }
        if (controls.Ability1Pressed) { controls.Ability1Pressed = false; UseAbility(0, now); }
        if (controls.Ability2Pressed) { controls.Ability2Pressed = false; UseAbility(1, now); }
        if (controls.Ability3Pressed) { controls.Ability3Pressed = false; UseAbility(2, now); }

        // Un tocco arrivato poco prima della fine dell'attesa viene eseguito appena possibile (una sola volta).
        if (bufferedUntil > 0f)
        {
            if (now > bufferedUntil) bufferedUntil = 0f;
            else if (now >= nextAttackAt) { bufferedUntil = 0f; DoAttack(now); }
        }

        MoveActor(now);
    }

    private void DiscardInput()
    {
        controls.AttackPressed = false;
        controls.DodgePressed = false;
        controls.Ability1Pressed = false;
        controls.Ability2Pressed = false;
        controls.Ability3Pressed = false;
        bufferedUntil = 0f;
    }

    private void MoveActor(float now)
    {
        Vector2 mv = controls.Move;
        Vector3 input = new Vector3(mv.x, 0f, mv.y);
        Vector3 pos = transform.position;
        if (now < dashUntil)
        {
            pos += dashDir * (DashSpeed * Time.deltaTime);
        }
        else if (input.sqrMagnitude > 0.01f)
        {
            pos += Vector3.ClampMagnitude(input, 1f) * (actor.Speed * Time.deltaTime);
            transform.forward = input;
        }
        transform.position = BestieV27Game.ClampToArena(pos);
    }

    // ------------------------------------------------------------------ combo
    private void TryAttack(float now)
    {
        if (now < nextAttackAt) { bufferedUntil = now + InputBuffer; return; }
        DoAttack(now);
    }

    private void DoAttack(float now)
    {
        if (now > comboExpireAt) comboStep = 0;     // finestra scaduta: la combo riparte dal primo colpo
        int step = comboStep;

        FaceNearestEnemy(AimAssistRange);
        Vector3 pos = transform.position;
        Vector3 fwd = Flat(transform.forward);
        bool finisher = step == 2;

        ApplyComboHits(pos, fwd, step);

        float yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
        if (finisher)
        {
            Vector3 center = pos + fwd * 1.9f + Vector3.up * 1f;
            BestieV29Effects.Slash(center, yaw, new Vector3(2.4f, 0.08f, 0.5f), new Vector3(4.6f, 0.08f, 0.9f), 0.22f, FinisherColor);
            BestieV29Effects.Ring(pos, 1.5f, ComboRange[2] * 2f + 1f, 0.3f, FinisherColor);
        }
        else
        {
            Vector3 center = pos + fwd * 1.3f + Vector3.up * 1f;
            BestieV29Effects.Slash(center, yaw, new Vector3(1.6f, 0.06f, 0.3f), new Vector3(2.8f, 0.06f, 0.4f), 0.12f, step == 0 ? SlashLight : SlashMid);
        }

        lastLockout = ComboLockout[step];
        nextAttackAt = now + lastLockout;
        if (finisher)
        {
            comboStep = 0;
            comboExpireAt = 0f;
            finisherFlashUntil = now + 0.8f;
        }
        else
        {
            comboStep = step + 1;
            comboExpireAt = nextAttackAt + ComboWindowAfterLockout;
        }
    }

    // Colpisce tutti i bot nell'arco e nella portata del colpo (nessuna fisica: nessun conflitto con i collider).
    private void ApplyComboHits(Vector3 pos, Vector3 fwd, int step)
    {
        float range = ComboRange[step] + HitRadius;
        for (int i = game.Bots.Count - 1; i >= 0; i--)
        {
            BestieActor b = game.Bots[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float dist = d.magnitude;
            if (dist > range) continue;
            Vector3 dir = dist > 0.01f ? d / dist : fwd;
            if (dist > 0.01f && Vector3.Dot(dir, fwd) < ComboMinDot[step]) continue;
            Vector3 hitPoint = b.transform.position + Vector3.up * 1f;
            if (b.Damage(ComboDamage[step]))
            {
                if (step == 2)
                {
                    BestieV29Effects.Spark(hitPoint, 0.5f, 1.7f, 0.22f, FinisherColor);
                    b.Knockback(dir, FinisherKnockback);
                }
                else
                {
                    BestieV29Effects.Spark(hitPoint, 0.3f, 0.9f, 0.14f, SparkColor);
                }
            }
        }
    }

    // Aiuto alla mira su mobile: prima di colpire ci si gira verso il nemico piu' vicino.
    private void FaceNearestEnemy(float range)
    {
        Vector3 pos = transform.position;
        float best = range * range;
        Vector3 bestDir = Vector3.zero;
        bool found = false;
        for (int i = 0; i < game.Bots.Count; i++)
        {
            BestieActor b = game.Bots[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq < best && sq > 0.0001f) { best = sq; bestDir = d; found = true; }
        }
        if (found) transform.forward = bestDir;
    }

    // ------------------------------------------------------------------ schivata
    private void TryDodge(float now)
    {
        if (now < dodgeReadyAt) return;
        dodgeReadyAt = now + DodgeCooldown;

        Vector2 mv = controls.Move;
        Vector3 dir = new Vector3(mv.x, 0f, mv.y);
        if (dir.sqrMagnitude < 0.04f) dir = transform.forward;
        dashDir = Flat(dir);
        dashUntil = now + DashDuration;
        transform.forward = dashDir;
        actor.Dodge(DodgeInvulnerability);
        BestieV29Effects.Ring(transform.position, 0.8f, 2.4f, 0.25f, DodgeColor);
    }

    // ------------------------------------------------------------------ abilita'
    private void UseAbility(int index, float now)
    {
        if (now < abilityReadyAt[index]) return;
        abilityReadyAt[index] = now + AbilityCooldown[index];
        Vector3 pos = transform.position;

        if (index == 0)
        {
            // Carica: scatto in avanti con danno nel punto di arrivo.
            FaceNearestEnemy(6f);
            Vector3 target = BestieV27Game.ClampToArena(pos + Flat(transform.forward) * 3.2f);
            transform.position = target;
            DamageInRadius(target, 2.3f, 32f, 5f);
            BestieV29Effects.Ring(target, 1.5f, 4.6f, 0.25f, SlashMid);
        }
        else if (index == 1)
        {
            // Martello: colpo ad area attorno al giocatore.
            DamageInRadius(pos, 3.5f, 38f, 6f);
            BestieV29Effects.Ring(pos, 1.5f, 7.4f, 0.35f, FinisherColor);
        }
        else
        {
            // Fortezza: cura e breve invulnerabilita'.
            actor.Heal(35f);
            actor.Dodge(DodgeInvulnerability);
            BestieV29Effects.Ring(pos, 1f, 4f, 0.4f, HealColor);
            BestieV29Effects.Spark(pos + Vector3.up * 2.2f, 0.3f, 1f, 0.35f, HealColor);
        }
    }

    private void DamageInRadius(Vector3 center, float radius, float damage, float knock)
    {
        float reach = radius + HitRadius;
        for (int i = game.Bots.Count - 1; i >= 0; i--)
        {
            BestieActor b = game.Bots[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - center;
            d.y = 0f;
            if (d.magnitude > reach) continue;
            Vector3 hitPoint = b.transform.position + Vector3.up * 1f;
            if (b.Damage(damage))
            {
                BestieV29Effects.Spark(hitPoint, 0.3f, 1.1f, 0.16f, SparkColor);
                if (knock > 0f) b.Knockback(d, knock);
            }
        }
    }

    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward;
    }
}
