using UnityEngine;

public class BestieActor : MonoBehaviour
{
    public string HeroName;
    public bool IsPlayer;
    public float MaxHealth = 100, Health = 100, Speed = 4.2f;
    public bool Invulnerable;
    private float invulnUntil;
    private Renderer bodyRenderer;
    public void SetBody(Renderer r) { bodyRenderer = r; }
    public void Damage(float amount)
    {
        if (Health <= 0 || Invulnerable || Time.time < invulnUntil) return;
        Health = Mathf.Max(0, Health - amount);
        if (Health <= 0) { BestieV27Game.Instance.ActorDied(this); Destroy(gameObject, 0.8f); }
    }
    public void Dodge() { invulnUntil = Time.time + 0.55f; Invulnerable = true; CancelInvoke(nameof(EndDodge)); Invoke(nameof(EndDodge), 0.58f); }
    private void EndDodge() { Invulnerable = false; }
    public void Heal(float amount) { Health = Mathf.Min(MaxHealth, Health + amount); }
}
