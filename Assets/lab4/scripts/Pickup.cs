using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    public ItemData item;
    public int count = 1;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider other)
    {
        var stats = other.GetComponentInParent<PlayerStats>();
        if (!stats) return;
        var inv = stats.GetComponent<Inventory>();

        switch (item.type)
        {
            case ItemType.Ammo:   stats.AddAmmo(item.amount * count); break;
            case ItemType.Health: stats.Heal(item.amount * count); break;
            case ItemType.Poison: stats.Damage(item.amount * count); break;
            case ItemType.Coin:   inv.AddCoins(item.value * count); break;
        }
        if (item.addToInventory) inv.Add(item, count);

        if (item.pickupSound)
            AudioSource.PlayClipAtPoint(item.pickupSound, transform.position);
        Destroy(gameObject);
    }
}
