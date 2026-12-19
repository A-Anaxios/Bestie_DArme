using UnityEngine;
public class BestieActor : MonoBehaviour
{
    public string HeroName;
    public bool IsPlayer;
    public float MaxHealth = 100f, Health = 100f, Speed = 4.2f;
    public bool Invulnerable;
    private float invulnUntil;

    public void Damage(float amount)
    {
        if (Health <= 0f || Invulnerable || Time.time < invulnUntil) return;
        Health = Mathf.Max(0f, Health - Mathf.Max(0f, amount));
        BestieV28CombatFeedback feedback = GetComponent<BestieV28CombatFeedback>();
        if (feedback != null) feedback.OnDamaged();
        if (Health <= 0f)
        {
            if (BestieV27Game.Instance != null) BestieV27Game.Instance.ActorDied(this);
            Destroy(gameObject, 0.8f);
        }
    }
    public void Dodge()
    {
        invulnUntil = Time.time + 0.55f;
        Invulnerable = true;
        CancelInvoke(nameof(EndDodge));
        Invoke(nameof(EndDodge), 0.58f);
    }
    private void EndDodge() { Invulnerable = false; }
    public void Heal(float amount) { Health = Mathf.Min(MaxHealth, Health + Mathf.Max(0f, amount)); }
}
