using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public PlayerStats stats;
    public Inventory inventory;
    public Slider healthBar, staminaBar, ammoBar;
    public TMP_Text ammoText, coinsText;

    void Update()
    {
        healthBar.value = stats.health / stats.maxHealth;
        staminaBar.value = stats.stamina / stats.maxStamina;
        ammoBar.value = (float)stats.ammo / stats.maxAmmo;
        ammoText.text = $"{stats.ammo}/{stats.maxAmmo}";
        coinsText.text = $"Monety: {inventory.coins}";
    }
}
