using UnityEngine;

// Controllo del giocatore: combo a 3 colpi (20/25/35 x moltiplicatore del personaggio), 3 abilita' dal database,
// schivata con scatto e invulnerabilita'. Funziona con qualunque personaggio (mischia ad arco o attacco a linea).
public class BestiePlayerController : MonoBehaviour
{
    private const float ComboWindowAfterLockout = 0.7f;   // dal colpo precedente passano circa 1,1 s in totale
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
    private BestieMatch match;
    private BestieCharacter def;

    private int comboStep;
    private float nextAttackAt, comboExpireAt, bufferedUntil, lastLockout = 0.38f, finisherFlashUntil;
    private float dodgeReadyAt, dashUntil;
    private Vector3 dashDir;
    private readonly float[] abilityReadyAt = new float[3];
    private BestieWeapon weapon;
    private BestieAbility[] loadout;
    private readonly BestieCastState cast = new BestieCastState();
    private int castIndex = -1;
    private BestieAim aim;
    private BestieAbilityIndicator indicator;
    private string castMessageKey = "";
    private float castMessageUntil;
    private Vector3 tickDir = Vector3.forward;
    private float speedBuffUntil, speedBuffMult = 1f;
    private int ticksLeft;
    private float nextTickAt, tickInterval;
    private BestieAbility tickAbility;
    private Vector3 tickCenter;
    private bool tickFollow;

    // ---- stato letto dall'HUD ----
    public BestieCharacter Def { get { return def; } }
    public BestieWeapon Weapon { get { return weapon; } }
    public BestieAbility[] Abilities { get { return loadout; } }
    public int CastIndex { get { return castIndex; } }
    public bool CastReady { get { return castIndex >= 0 && cast.Ready; } }
    public bool CastValid { get { return aim.InRange; } }
    public float CastProgress01 { get { return castIndex >= 0 ? cast.Progress01 : 0f; } }
    public float CastRemaining { get { return castIndex >= 0 ? cast.Remaining : 0f; } }
    public BestieAim Aim { get { return aim; } }
    public string CastMessageKey { get { return Time.unscaledTime < castMessageUntil ? castMessageKey : ""; } }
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
            case BestieV29Input.ButtonAbility1: return loadout[0].Cooldown;
            case BestieV29Input.ButtonAbility2: return loadout[1].Cooldown;
            case BestieV29Input.ButtonAbility3: return loadout[2].Cooldown;
            default: return 1f;
        }
    }

    private bool AimAssistOn { get { BestieSettings s = BestieSettings.Instance; return s == null || s.AimAssist; } }

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        match = BestieMatch.Instance;
        controls = match != null ? match.Controls : null;
        def = actor.Def != null ? actor.Def : BestieDatabase.Characters[0];
        weapon = BestieWeaponDatabase.Get(BestieWeaponSelection.Get(def.Id));
        loadout = BestieLoadout.For(def.Id, weapon.Id);
        lastLockout = def.Lockout[0] * weapon.LockoutMult;
        indicator = new GameObject("Ability Indicator").AddComponent<BestieAbilityIndicator>();
    }

    private void Update()
    {
        if (match == null || controls == null) return;
        if (match.Over || match.Paused || actor.IsDead) { DiscardInput(); return; }

        float now = Time.time;
        // Ogni pressione di un pulsante genera un solo evento (flag consumato subito).
        if (controls.AttackPressed) { controls.AttackPressed = false; TryAttack(now); }
        if (controls.DodgePressed) { controls.DodgePressed = false; TryDodge(now); }
        UpdateAbilities(now);

        // Un tocco arrivato poco prima della fine dell'attesa viene eseguito una sola volta appena possibile.
        if (bufferedUntil > 0f)
        {
            if (now > bufferedUntil) bufferedUntil = 0f;
            else if (now >= nextAttackAt) { bufferedUntil = 0f; DoAttack(now); }
        }

        if (ticksLeft > 0 && now >= nextTickAt) RunTick();
        MoveActor(now);
    }

    private void DiscardInput()
    {
        controls.AttackPressed = false;
        controls.DodgePressed = false;
        for (int i = 0; i < 3; i++) { controls.AbilityPressed[i] = false; controls.AbilityReleased[i] = false; }
        if (castIndex >= 0) EndCast();
        bufferedUntil = 0f;
    }

    private void MoveActor(float now)
    {
        Vector2 mv = controls.Move;
        Vector3 input = new Vector3(mv.x, 0f, mv.y);
        Vector3 pos = transform.position;
        Vector3 start = pos;
        if (now < dashUntil)
        {
            pos += dashDir * (DashSpeed * Time.deltaTime);
        }
        else if (input.sqrMagnitude > 0.01f)
        {
            float spd = actor.Speed * (now < speedBuffUntil ? speedBuffMult : 1f) * CastMoveMultiplier();
            pos += Vector3.ClampMagnitude(input, 1f) * (spd * Time.deltaTime);
            if (CanRotateNow()) transform.forward = input;
        }
        pos = BestieMatch.ClampToArena(pos);
        match.TutMoved += (pos - start).magnitude;
        transform.position = pos;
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
        bool line = def.Shape == BestieAttackShape.Line;

        if (AimAssistOn) FaceNearestEnemy(line ? def.Range[step] : AimAssistRange);
        Vector3 pos = transform.position;
        Vector3 fwd = Flat(transform.forward);
        int hits = line ? ApplyLineHits(pos, fwd, step) : ApplyArcHits(pos, fwd, step);

        float yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
        bool finisher = step == 2;
        Color col = finisher ? FinisherColor : (step == 0 ? SlashLight : SlashMid);
        if (line)
        {
            float len = def.Range[step] + weapon.RangeBonus;
            Vector3 center = pos + fwd * (len * 0.5f) + Vector3.up * 1f;
            BestieV29Effects.Slash(center, yaw, new Vector3(0.12f, 0.08f, len), new Vector3(finisher ? 0.5f : 0.28f, 0.08f, len), 0.14f, col);
        }
        else if (finisher)
        {
            Vector3 center = pos + fwd * 1.9f + Vector3.up * 1f;
            BestieV29Effects.Slash(center, yaw, new Vector3(2.4f, 0.08f, 0.5f), new Vector3(4.6f, 0.08f, 0.9f), 0.22f, col);
        }
        else
        {
            Vector3 center = pos + fwd * 1.3f + Vector3.up * 1f;
            BestieV29Effects.Slash(center, yaw, new Vector3(1.6f, 0.06f, 0.3f), new Vector3(2.8f, 0.06f, 0.4f), 0.12f, col);
        }
        if (finisher) BestieV29Effects.Ring(pos, 1.5f, def.Range[2] * 2f + 1f, 0.3f, FinisherColor);

        BestieAudio.Sfx(BestieSfx.Swing);
        match.TutAttacks++;
        lastLockout = def.Lockout[step] * weapon.LockoutMult;
        nextAttackAt = now + lastLockout;
        if (finisher)
        {
            if (hits > 0) match.Finishers++;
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

    private bool HitTarget(BestieActor b, float dmg, Vector3 dir, float knock, bool big)
    {
        Vector3 hp = b.transform.position + Vector3.up * 1f;
        if (!b.Damage(dmg, actor)) return false;
        BestieV29Effects.Spark(hp, big ? 0.5f : 0.3f, big ? 1.7f : 0.9f, big ? 0.22f : 0.14f, big ? FinisherColor : SparkColor);
        if (knock > 0f) b.Knockback(dir, knock);
        return true;
    }

    // Mischia: colpisce tutti i nemici nell'arco e nella portata del colpo (nessuna fisica, nessun collider).
    private int ApplyArcHits(Vector3 pos, Vector3 fwd, int step)
    {
        float range = def.Range[step] + weapon.RangeBonus + HitRadius;
        float dmg = def.ComboDamage(step) * weapon.DamageMult;
        int hits = 0;
        for (int i = match.Enemies.Count - 1; i >= 0; i--)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float dist = d.magnitude;
            if (dist > range) continue;
            Vector3 dir = dist > 0.01f ? d / dist : fwd;
            if (dist > 0.01f && Vector3.Dot(dir, fwd) < def.MinDot[step]) continue;
            if (HitTarget(b, dmg, dir, step == 2 ? FinisherKnockback : 0f, step == 2)) hits++;
        }
        return hits;
    }

    // Distanza: i primi due colpi colpiscono il nemico piu' vicino sulla linea, il terzo li attraversa tutti.
    private int ApplyLineHits(Vector3 pos, Vector3 fwd, int step)
    {
        float range = def.Range[step] + weapon.RangeBonus;
        float halfW = def.AttackWidth * 0.5f + HitRadius;
        float dmg = def.ComboDamage(step) * weapon.DamageMult;
        bool pierce = step == 2;
        Vector3 side = new Vector3(fwd.z, 0f, -fwd.x);
        BestieActor nearest = null;
        float nearestF = float.MaxValue;
        int hits = 0;
        for (int i = match.Enemies.Count - 1; i >= 0; i--)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float f = Vector3.Dot(d, fwd);
            if (f < -0.3f || f > range + HitRadius) continue;
            if (Mathf.Abs(Vector3.Dot(d, side)) > halfW) continue;
            if (pierce) { if (HitTarget(b, dmg, fwd, FinisherKnockback * 0.5f, true)) hits++; }
            else if (f < nearestF) { nearestF = f; nearest = b; }
        }
        if (!pierce && nearest != null && HitTarget(nearest, dmg, fwd, 0f, false)) hits++;
        return hits;
    }

    // Mira assistita (opzione): prima di colpire ci si gira verso il nemico piu' vicino.
    private void FaceNearestEnemy(float range)
    {
        Vector3 pos = transform.position;
        float best = range * range;
        Vector3 bestDir = Vector3.zero;
        bool found = false;
        for (int i = 0; i < match.Enemies.Count; i++)
        {
            BestieActor b = match.Enemies[i];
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
        match.TutDodges++;
        BestieAudio.Sfx(BestieSfx.Dodge);

        Vector2 mv = controls.Move;
        Vector3 dir = new Vector3(mv.x, 0f, mv.y);
        if (dir.sqrMagnitude < 0.04f) dir = transform.forward;
        dashDir = Flat(dir);
        dashUntil = now + DashDuration;
        transform.forward = dashDir;
        actor.Dodge(DodgeInvulnerability);
        BestieV29Effects.Ring(transform.position, 0.8f, 2.4f, 0.25f, DodgeColor);
    }

    // ------------------------------------------------------------------ abilita' con puntamento e cast (v31)
    private float CastMoveMultiplier()
    {
        if (castIndex < 0 || cast.Ready) return 1f;
        BestieAbility ab = loadout[castIndex];
        return ab.MovementWhileCasting ? ab.MovementSpeedMultiplier : 0f;
    }

    private bool CanRotateNow() { return castIndex < 0 || loadout[castIndex].CanRotateWhileCasting; }

    private void Message(string key) { castMessageKey = key; castMessageUntil = Time.unscaledTime + 1.2f; }

    // Il giocatore tiene premuto il pulsante: compare l'indicatore (rosso), parte il cast, quando e' pronto diventa verde.
    // Al rilascio l'abilita' viene eseguita; tornando sul pulsante prima di rilasciare si annulla.
    private void UpdateAbilities(float now)
    {
        for (int i = 0; i < 3; i++)
        {
            if (!controls.AbilityPressed[i]) continue;
            controls.AbilityPressed[i] = false;
            if (castIndex < 0) BeginCast(i, now);      // un solo cast alla volta
        }
        if (castIndex < 0) return;

        int ci = castIndex;
        BestieAbility ab = loadout[ci];
        bool released = controls.AbilityReleased[ci];
        controls.AbilityReleased[ci] = false;

        bool auto = cast.Tick(Time.deltaTime);
        UpdateAim(ab, ci);
        indicator.Show(ab, transform.position, aim, cast.Progress01, cast.Ready, aim.InRange);
        if (auto) { Execute(ci, now); return; }
        if (released)
        {
            BestieCastResult res = cast.Release(controls.AbilityReleaseOnButton[ci]);
            if (res == BestieCastResult.Execute)
            {
                if (aim.InRange) Execute(ci, now);
                else { Message("cast_out_of_range"); EndCast(); }
            }
            else if (res == BestieCastResult.Cancel) { Message("cast_cancelled"); EndCast(); }
        }
        else if (!controls.AbilityHeld[ci] && !cast.ReleasedEarly) EndCast();
    }

    private void BeginCast(int i, float now)
    {
        if (i >= loadout.Length) return;
        if (now < abilityReadyAt[i]) { Message("cast_cooldown"); return; }
        castIndex = i;
        cast.Begin(loadout[i]);
        aim = new BestieAim { Origin = transform.position, Direction = Flat(transform.forward), Point = transform.position, InRange = true };
        BestieAudio.Sfx(BestieSfx.Click);
    }

    // Il tempo di recupero parte solo quando l'abilita' viene davvero eseguita.
    private void Execute(int i, float now)
    {
        BestieAbility ab = loadout[i];
        BestieAim a = aim;
        abilityReadyAt[i] = now + ab.Cooldown;
        match.TutAbilities++;
        BestieAudio.Sfx(BestieSfx.Ability);
        EndCast();
        ExecuteAbility(ab, a);
    }

    private void EndCast()
    {
        castIndex = -1;
        cast.Reset();
        if (indicator != null) indicator.Hide();
    }

    // Chiamato da BestieActor quando il giocatore subisce danno: interrompe la preparazione se l'abilita' e' interrompibile
    // (ricarica ridotta al 25%). Una volta verde (pronta) il cast non si interrompe piu'.
    public void OnDamaged()
    {
        if (castIndex < 0) return;
        int ci = castIndex;
        if (!cast.Interrupt()) return;
        abilityReadyAt[ci] = Time.time + loadout[ci].Cooldown * 0.25f;
        Message("cast_interrupted");
        EndCast();
    }

    private static bool MouseGround(out Vector3 point)
    {
        point = Vector3.zero;
        Camera cam = Camera.main;
        if (cam == null) return false;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        float t;
        if (!plane.Raycast(ray, out t)) return false;
        point = ray.GetPoint(t);
        return true;
    }

    private void UpdateAim(BestieAbility ab, int ci)
    {
        Vector3 origin = transform.position;
        Vector3 fwd = Flat(transform.forward);
        bool hasEnemy = false;
        Vector3 enemyPos = Vector3.zero;
        float reach = ab.Range + ab.Radius + 1f;
        float best = reach * reach;
        for (int i = 0; i < match.Enemies.Count; i++)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - origin;
            d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq < best) { best = sq; hasEnemy = true; enemyPos = b.transform.position; }
        }
        Vector3 g;
        if (controls.AbilityMouseAim[ci] && MouseGround(out g)) aim = BestieAbilityTargeting.FromPoint(ab, origin, fwd, g);
        else aim = BestieAbilityTargeting.FromDrag(ab, origin, fwd, controls.AbilityDrag[ci], controls.AbilityDragged[ci], hasEnemy, enemyPos, AimAssistOn);
        if (ab.CanRotateWhileCasting && aim.HasDirection) transform.forward = aim.Direction;
    }

    private void ExecuteAbility(BestieAbility ab, BestieAim a)
    {
        Vector3 pos = transform.position;
        Vector3 dir = a.HasDirection ? a.Direction : Flat(transform.forward);
        float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        switch (ab.Kind)
        {
            case BestieAbilityKind.Dash:
            {
                Vector3 target = BestieMatch.ClampToArena(pos + dir * ab.Range);
                transform.position = target;
                if (ab.Invulnerable > 0f) actor.Dodge(ab.Invulnerable);
                if (ab.Damage > 0f) AreaHit(target, ab.Radius, ab.Damage, ab.Knockback);
                BestieV29Effects.Ring(target, 1.2f, Mathf.Max(2.4f, ab.Radius * 2f), 0.25f, SlashMid);
                break;
            }
            case BestieAbilityKind.Area:
            {
                if (ab.Ticks > 1) StartTicks(ab, true, pos);
                else AreaHit(pos, ab.Radius, ab.Damage, ab.Knockback);
                BestieV29Effects.Ring(pos, 1.5f, ab.Radius * 2f, 0.35f, FinisherColor);
                break;
            }
            case BestieAbilityKind.Line:
            {
                tickDir = dir;
                if (ab.Ticks > 1) StartTicks(ab, true, pos);
                else LineAbility(pos, dir, ab);
                BestieV29Effects.Slash(pos + dir * (ab.Range * 0.5f) + Vector3.up * 1f, yaw,
                    new Vector3(0.15f, 0.1f, ab.Range), new Vector3(ab.Radius * 0.6f, 0.1f, ab.Range), 0.2f, FinisherColor);
                break;
            }
            case BestieAbilityKind.Zone:
            {
                Vector3 center = a.Point;
                if (ab.Ticks > 1) StartTicks(ab, false, center);
                else AreaHit(center, ab.Radius, ab.Damage, ab.Knockback);
                BestieV29Effects.Ring(center, 1.2f, ab.Radius * 2f, Mathf.Max(0.4f, ab.Duration), FinisherColor);
                break;
            }
            case BestieAbilityKind.Cone:
            {
                ConeHit(pos, dir, ab);
                BestieV29Effects.Slash(pos + dir * (ab.Range * 0.6f) + Vector3.up * 1f, yaw,
                    new Vector3(ab.Range * 1.2f, 0.08f, 0.4f), new Vector3(ab.Range * 1.7f, 0.08f, 0.7f), 0.2f, FinisherColor);
                break;
            }
            default:
            {
                if (ab.Heal > 0f) actor.Heal(ab.Heal);
                if (ab.Invulnerable > 0f) actor.Dodge(ab.Invulnerable);
                if (ab.SpeedMult > 1f) { speedBuffMult = ab.SpeedMult; speedBuffUntil = Time.time + ab.Duration; }
                BestieV29Effects.Ring(pos, 1f, 4f, 0.4f, HealColor);
                BestieV29Effects.Spark(pos + Vector3.up * 2.2f, 0.3f, 1f, 0.35f, HealColor);
                break;
            }
        }
    }

    private void ConeHit(Vector3 pos, Vector3 dir, BestieAbility ab)
    {
        for (int i = match.Enemies.Count - 1; i >= 0; i--)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float dist = d.magnitude;
            Vector3 dn = dist > 0.01f ? d / dist : dir;
            if (!BestieAbilityTargeting.InCone(pos, dir, ab.Range + HitRadius, ab.ConeAngle, b.transform.position)) continue;
            HitTarget(b, ab.Damage, dn, ab.Knockback, true);
        }
    }

    private void LineAbility(Vector3 pos, Vector3 fwd, BestieAbility ab)
    {
        float halfW = ab.Radius * 0.5f + HitRadius;
        Vector3 side = new Vector3(fwd.z, 0f, -fwd.x);
        for (int i = match.Enemies.Count - 1; i >= 0; i--)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - pos;
            d.y = 0f;
            float f = Vector3.Dot(d, fwd);
            if (f < -0.3f || f > ab.Range + HitRadius) continue;
            if (Mathf.Abs(Vector3.Dot(d, side)) > halfW) continue;
            HitTarget(b, ab.Damage, fwd, ab.Knockback, true);
        }
    }

    private void StartTicks(BestieAbility ab, bool follow, Vector3 center)
    {
        tickAbility = ab;
        tickFollow = follow;
        tickCenter = center;
        ticksLeft = ab.Ticks;
        tickInterval = ab.Duration / Mathf.Max(1, ab.Ticks);
        nextTickAt = Time.time;
    }

    private void RunTick()
    {
        Vector3 c = tickFollow ? transform.position : tickCenter;
        if (tickAbility.Kind == BestieAbilityKind.Line) LineAbility(transform.position, tickDir, tickAbility);
        else AreaHit(c, tickAbility.Radius, tickAbility.Damage, tickAbility.Knockback);
        BestieV29Effects.Ring(c, tickAbility.Radius * 1.2f, tickAbility.Radius * 2f, 0.18f, SlashMid);
        ticksLeft--;
        nextTickAt += tickInterval;
    }

    private void AreaHit(Vector3 center, float radius, float damage, float knock)
    {
        float reach = radius + HitRadius;
        for (int i = match.Enemies.Count - 1; i >= 0; i--)
        {
            BestieActor b = match.Enemies[i];
            if (b == null || b.IsDead) continue;
            Vector3 d = b.transform.position - center;
            d.y = 0f;
            if (d.magnitude > reach) continue;
            HitTarget(b, damage, d, knock, false);
        }
    }

    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward;
    }
}
