using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public int maxAmmo = 30;
    public float maxStamina = 100f, drainPerSec = 25f, regenPerSec = 15f, resumeAt = 25f;

    public float health, stamina;
    public int ammo;
    bool exhausted;
    Vector3 startPos;

    // bieg dozwolony tylko, gdy gracz nie jest wyczerpany
    public bool CanSprint => !exhausted && stamina > 0f;

    void Awake() { health = maxHealth; stamina = maxStamina; ammo = maxAmmo; }
    void Start() { startPos = transform.position; }

    public void UseStamina(bool sprinting, float dt)
    {
        if (sprinting)
        {
            stamina = Mathf.Max(0f, stamina - drainPerSec * dt);
            if (stamina <= 0f) exhausted = true;          // koniec sił: bieg zablokowany
        }
        else
        {
            stamina = Mathf.Min(maxStamina, stamina + regenPerSec * dt);
            if (exhausted && stamina >= resumeAt) exhausted = false;
        }
    }

    public bool TryUseAmmo(int n = 1) { if (ammo < n) return false; ammo -= n; return true; }
    public void AddAmmo(int n) => ammo = Mathf.Min(maxAmmo, ammo + n);
    public void Heal(float n) => health = Mathf.Min(maxHealth, health + n);

    public void Damage(float n)
    {
        health = Mathf.Max(0f, health - n);
        if (health <= 0f) Die();
    }

    void Die()   // respawn w punkcie startowym
    {
        var cc = GetComponent<CharacterController>();
        cc.enabled = false;
        transform.position = startPos;
        cc.enabled = true;
        health = maxHealth; stamina = maxStamina; ammo = maxAmmo;
    }
}
